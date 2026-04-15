using System;
using System.Collections.Generic;
using PaellaPanic.Core;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // 1) Add to an object in Gameplay scene (for example "GameplayController").
    // 2) Assign a RecipeData asset in Inspector (optional: fallback recipe auto-generated if empty).
    // 3) Ingredient buttons/sliders/input fields call the Submit* methods.
    public class GameplayController : MonoBehaviour
    {
        public static GameplayController Instance { get; private set; }

        [Header("Recipe Source")]
        [SerializeField] private RecipeData recipeData;

        [Header("Scoring")]
        [SerializeField] private int scorePerSuccess = 10;
        [SerializeField] private int penaltyPerMistake = 2;

        private readonly List<RecipeStep> _fallbackSteps = new List<RecipeStep>();
        private IReadOnlyList<RecipeStep> _activeSteps;
        private int _currentStepIndex;
        private bool _isRecipeRunning;
        private int _mistakes;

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

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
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
            _mistakes = 0;

            if (_activeSteps == null || _activeSteps.Count == 0)
            {
                Debug.LogError("[Paella Panic] Recipe has no steps. Gameplay cannot start.");
                _isRecipeRunning = false;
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

            _isRecipeRunning = true;
            _currentStepIndex = 0;
            PublishStep();
            PublishFeedback(true, "Recipe started. Follow the paella steps!");
        }

        public bool SubmitIngredient(string ingredientId)
        {
            RecipeStep step = CurrentStep;
            if (!CanProcessInput(step, RecipeActionType.Ingredient))
            {
                return false;
            }

            bool isValid = step.ValidateIngredient(ingredientId);
            HandleValidationResult(
                isValid,
                $"Correct ingredient: {ingredientId}",
                $"Wrong ingredient: {ingredientId}. Expected: {step.GetExpectedValueLabel()}");

            return isValid;
        }

        public bool SubmitTiming(float inputSeconds)
        {
            RecipeStep step = CurrentStep;
            if (!CanProcessInput(step, RecipeActionType.Timing))
            {
                return false;
            }

            bool isValid = step.ValidateTiming(inputSeconds);
            HandleValidationResult(
                isValid,
                $"Timing success: {inputSeconds:0.00}s",
                $"Timing failed: {inputSeconds:0.00}s. Expected: {step.GetExpectedValueLabel()}s");

            return isValid;
        }

        public bool SubmitHeat(float heatLevel)
        {
            RecipeStep step = CurrentStep;
            if (!CanProcessInput(step, RecipeActionType.Heat))
            {
                return false;
            }

            bool isValid = step.ValidateHeat(heatLevel);
            HandleValidationResult(
                isValid,
                $"Heat correct: {heatLevel:0.00}",
                $"Heat incorrect: {heatLevel:0.00}. Expected: {step.GetExpectedValueLabel()}");

            return isValid;
        }

        private bool CanProcessInput(RecipeStep step, RecipeActionType submittedType)
        {
            if (!_isRecipeRunning || step == null)
            {
                return false;
            }

            if (step.StepType == submittedType)
            {
                return true;
            }

            PublishFeedback(false, $"This step requires: {step.StepType}. Input ignored.");
            return false;
        }

        private void HandleValidationResult(bool isSuccess, string successMessage, string errorMessage)
        {
            if (!_isRecipeRunning)
            {
                return;
            }

            if (isSuccess)
            {
                GameManager.Instance?.AddScore(scorePerSuccess);
                PublishFeedback(true, successMessage);
                AdvanceStep();
                return;
            }

            _mistakes++;
            GameManager.Instance?.AddScore(-Mathf.Abs(penaltyPerMistake));
            PublishFeedback(false, errorMessage);
        }

        private void AdvanceStep()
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

            int finalScore = GameManager.Instance != null ? GameManager.Instance.CurrentScore : 0;
            Debug.Log($"[Paella Panic] Recipe completed. Mistakes: {_mistakes}, Final Score: {finalScore}");
            OnRecipeFinished?.Invoke(isSuccess, finalScore);

            GameManager.Instance?.EndGame(finalScore);
        }

        private IReadOnlyList<RecipeStep> BuildActiveStepList()
        {
            if (recipeData != null && recipeData.HasSteps())
            {
                return recipeData.Steps;
            }

            // Fallback lets the loop be testable even before creating ScriptableObject assets.
            return BuildFallbackRecipe();
        }

        private IReadOnlyList<RecipeStep> BuildFallbackRecipe()
        {
            if (_fallbackSteps.Count > 0)
            {
                return _fallbackSteps;
            }

            // If no asset recipe is assigned, designers can still test quickly by creating one later.
            string fallbackJson = @"[
                { ""stepType"": 0, ""expectedIngredientId"": ""rice"", ""customInstruction"": ""Add rice"" },
                { ""stepType"": 1, ""expectedTimingSeconds"": 1.00, ""timingToleranceSeconds"": 0.25, ""customInstruction"": ""Stir for ~1 second"" },
                { ""stepType"": 2, ""expectedHeatLevel"": 0.70, ""heatTolerance"": 0.10, ""customInstruction"": ""Set heat to medium-high (0.70)"" }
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
