using System;
using System.Collections.Generic;
using PaellaPanic.Core;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // 1) Add to a Gameplay scene object (for example "GameplayController").
    // 2) Assign RecipeData, ScoreManager, HeatController, TimingController in Inspector
    //    (or let this script auto-create ScoreManager if missing).
    public class GameplayController : MonoBehaviour
    {
        public static GameplayController Instance { get; private set; }

        [Header("Recipe Source")]
        [SerializeField] private RecipeData recipeData;

        [Header("Subsystem References")]
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private HeatController heatController;
        [SerializeField] private TimingController timingController;

        private readonly List<RecipeStep> _fallbackSteps = new List<RecipeStep>();
        private IReadOnlyList<RecipeStep> _activeSteps;
        private int _currentStepIndex;
        private bool _isRecipeRunning;
        private bool _isSubmissionLocked;

        public event Action<RecipeData> OnRecipeLoaded;
        public event Action<RecipeStep, int, int> OnStepChanged;
        public event Action<bool, string> OnFeedback;
        public event Action<bool, int> OnRecipeFinished;

        public RecipeStep CurrentStep =>
            _activeSteps != null && _currentStepIndex >= 0 && _currentStepIndex < _activeSteps.Count
                ? _activeSteps[_currentStepIndex]
                : null;

        public int CurrentStepNumber => _activeSteps == null || _activeSteps.Count == 0
            ? 0
            : Mathf.Clamp(_currentStepIndex + 1, 1, _activeSteps.Count);

        public int TotalSteps => _activeSteps != null ? _activeSteps.Count : 0;
        public ScoreManager ScoreManager => scoreManager;
        public HeatController HeatController => heatController;
        public TimingController TimingController => timingController;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EnsureDependencies();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Start()
        {
            LoadRecipe(recipeData);
            StartRecipe();
        }

        public void LoadRecipe(RecipeData newRecipe)
        {
            recipeData = newRecipe;
            _activeSteps = BuildActiveStepList();
            _currentStepIndex = 0;
            _isSubmissionLocked = false;

            if (_activeSteps == null || _activeSteps.Count == 0)
            {
                _isRecipeRunning = false;
                PublishFeedback(false, "Recipe has no steps.");
                return;
            }

            Debug.Log($"[Paella Panic] Loaded recipe with {_activeSteps.Count} step(s).");
            OnRecipeLoaded?.Invoke(recipeData);
        }

        public void StartRecipe()
        {
            if (_activeSteps == null || _activeSteps.Count == 0)
            {
                return;
            }

            if (heatController == null)
            {
                Debug.LogWarning("[Paella Panic] HeatController is not assigned. Heat steps will fail.");
            }

            if (timingController == null)
            {
                Debug.LogWarning("[Paella Panic] TimingController is not assigned. Timing steps will fail.");
            }

            scoreManager.ResetForMatch();
            heatController?.ResetHeat();
            timingController?.ResetTiming();

            _isRecipeRunning = true;
            _isSubmissionLocked = false;
            _currentStepIndex = 0;

            PublishStep();
            PublishFeedback(true, "Recipe started. Follow the step instructions.");
        }

        public bool SubmitIngredient(string ingredientId)
        {
            if (!TryBeginSubmission(RecipeActionType.Ingredient, out RecipeStep step))
            {
                return false;
            }

            bool isCorrect = step.ValidateIngredient(ingredientId);
            if (isCorrect)
            {
                scoreManager.ApplyCorrectIngredientBonus();
                PublishFeedback(true, $"Correct ingredient: {ingredientId}");
                CompleteStepOnce();
            }
            else
            {
                scoreManager.ApplyWrongIngredientPenalty();
                PublishFeedback(false, $"Wrong ingredient: {ingredientId}. Expected: {step.ExpectedIngredientId}");
            }

            EndSubmission();
            return isCorrect;
        }

        // Compatibility overload for existing UI hooks that previously sent raw values.
        public bool SubmitTiming(float ignoredInput)
        {
            return SubmitTiming();
        }

        public bool SubmitTiming()
        {
            if (!TryBeginSubmission(RecipeActionType.Timing, out RecipeStep step))
            {
                return false;
            }

            TimingEvaluationResult result = timingController != null
                ? timingController.EvaluateSubmission(step)
                : new TimingEvaluationResult(StepEvaluationGrade.Invalid, 0f, 0f, "TimingController is missing.");

            bool advanced = HandleTimingResult(result);
            EndSubmission();
            return advanced;
        }

        // Compatibility overload for existing UI hooks that previously sent raw values.
        public bool SubmitHeat(float ignoredInput)
        {
            return SubmitHeat();
        }

        public bool SubmitHeat()
        {
            if (!TryBeginSubmission(RecipeActionType.Heat, out RecipeStep step))
            {
                return false;
            }

            HeatEvaluationResult result = heatController != null
                ? heatController.EvaluateSubmission(step)
                : new HeatEvaluationResult(StepEvaluationGrade.Invalid, 0f, 0f, "HeatController is missing.");

            bool advanced = HandleHeatResult(result);
            EndSubmission();
            return advanced;
        }

        private bool TryBeginSubmission(RecipeActionType submittedType, out RecipeStep step)
        {
            step = CurrentStep;

            if (!_isRecipeRunning || step == null)
            {
                PublishFeedback(false, "No active recipe step to process.");
                return false;
            }

            if (_isSubmissionLocked)
            {
                PublishFeedback(false, "Input locked: processing previous submission.");
                return false;
            }

            if (step.StepType != submittedType)
            {
                PublishFeedback(false, $"This step expects {step.StepType}, not {submittedType}.");
                scoreManager.ApplyCriticalErrorPenalty($"Unexpected input type ({submittedType})");
                return false;
            }

            _isSubmissionLocked = true;
            return true;
        }

        private void EndSubmission()
        {
            _isSubmissionLocked = false;
        }

        private bool HandleTimingResult(TimingEvaluationResult result)
        {
            switch (result.Grade)
            {
                case StepEvaluationGrade.Perfect:
                    scoreManager.ApplyPerfectTimingBonus();
                    PublishFeedback(true, result.Message);
                    CompleteStepOnce();
                    return true;
                case StepEvaluationGrade.Good:
                    PublishFeedback(true, result.Message);
                    CompleteStepOnce();
                    return true;
                case StepEvaluationGrade.Bad:
                    scoreManager.ApplyWrongTimingPenalty();
                    PublishFeedback(false, result.Message);
                    return false;
                default:
                    scoreManager.ApplyCriticalErrorPenalty("Invalid timing submission");
                    PublishFeedback(false, result.Message);
                    return false;
            }
        }

        private bool HandleHeatResult(HeatEvaluationResult result)
        {
            switch (result.Grade)
            {
                case StepEvaluationGrade.Perfect:
                    scoreManager.ApplyPerfectHeatBonus();
                    PublishFeedback(true, result.Message);
                    CompleteStepOnce();
                    return true;
                case StepEvaluationGrade.Good:
                    PublishFeedback(true, result.Message);
                    CompleteStepOnce();
                    return true;
                case StepEvaluationGrade.Bad:
                    scoreManager.ApplyBadHeatPenalty();
                    PublishFeedback(false, result.Message);
                    return false;
                default:
                    scoreManager.ApplyCriticalErrorPenalty("Invalid heat submission");
                    PublishFeedback(false, result.Message);
                    return false;
            }
        }

        private void CompleteStepOnce()
        {
            _currentStepIndex++;

            if (_activeSteps != null && _currentStepIndex < _activeSteps.Count)
            {
                PublishStep();
                return;
            }

            FinishRecipe(true);
        }

        private void PublishStep()
        {
            RecipeStep step = CurrentStep;
            if (step == null || _activeSteps == null)
            {
                return;
            }

            OnStepChanged?.Invoke(step, _currentStepIndex + 1, _activeSteps.Count);
            Debug.Log($"[Paella Panic] Step {_currentStepIndex + 1}/{_activeSteps.Count}: {step.GetInstruction()}");
        }

        private void PublishFeedback(bool isSuccess, string message)
        {
            if (isSuccess)
            {
                Debug.Log($"[Paella Panic] SUCCESS: {message}");
            }
            else
            {
                Debug.LogWarning($"[Paella Panic] ERROR: {message}");
            }

            OnFeedback?.Invoke(isSuccess, message);
        }

        private void FinishRecipe(bool isSuccess)
        {
            _isRecipeRunning = false;
            _isSubmissionLocked = false;

            int finalScore = scoreManager != null ? scoreManager.CurrentScore : 0;
            Debug.Log($"[Paella Panic] Recipe completed. Final Score: {finalScore}");
            OnRecipeFinished?.Invoke(isSuccess, finalScore);

            GameManager.Instance?.EndGame(finalScore);
        }

        private void EnsureDependencies()
        {
            if (scoreManager == null)
            {
                scoreManager = ScoreManager.Instance;
            }

            if (scoreManager == null)
            {
                GameObject scoreObject = new GameObject(nameof(ScoreManager));
                scoreManager = scoreObject.AddComponent<ScoreManager>();
            }

            if (heatController == null)
            {
                heatController = FindObjectOfType<HeatController>();
            }

            if (timingController == null)
            {
                timingController = FindObjectOfType<TimingController>();
            }
        }

        private IReadOnlyList<RecipeStep> BuildActiveStepList()
        {
            if (recipeData != null && recipeData.HasSteps())
            {
                return recipeData.Steps;
            }

            // Fallback recipe keeps gameplay testable before creating ScriptableObject assets.
            return BuildFallbackRecipe();
        }

        private IReadOnlyList<RecipeStep> BuildFallbackRecipe()
        {
            if (_fallbackSteps.Count > 0)
            {
                return _fallbackSteps;
            }

            string fallbackJson = @"[
                { ""stepType"": 0, ""expectedIngredientId"": ""rice"", ""customInstruction"": ""Add rice"" },
                { ""stepType"": 1, ""expectedTimingSeconds"": 0.55, ""timingToleranceSeconds"": 0.15, ""customInstruction"": ""Tap when marker reaches ~0.55"" },
                { ""stepType"": 2, ""expectedHeatLevel"": 0.70, ""heatTolerance"": 0.12, ""customInstruction"": ""Submit heat around 0.70"" }
            ]";

            RecipeStep[] parsed = JsonHelper.FromJson<RecipeStep>(fallbackJson);
            if (parsed != null)
            {
                _fallbackSteps.AddRange(parsed);
            }

            return _fallbackSteps;
        }

        private static class JsonHelper
        {
            [Serializable]
            private class Wrapper<T>
            {
                public T[] items;
            }

            public static T[] FromJson<T>(string json)
            {
                string wrapped = $"{{\"items\":{json}}}";
                Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(wrapped);
                return wrapper != null ? wrapper.items : null;
            }
        }
    }
}
