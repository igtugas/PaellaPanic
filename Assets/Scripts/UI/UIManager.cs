using PaellaPanic.Core;
using PaellaPanic.Gameplay;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace PaellaPanic.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels (Optional)")]
        [Tooltip("Assign only the panel(s) used in this scene.")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject gameplayPanel;
        [SerializeField] private GameObject resultPanel;

        [Header("Labels (Optional)")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text resultScoreText;
        [SerializeField] private Text currentStepText;
        [SerializeField] private Text feedbackText;

        [Header("Gameplay Inputs (Optional)")]
        [SerializeField] private InputField timingInputField;
        [SerializeField] private Slider heatSlider;
        [SerializeField] private GameplayController gameplayController;

        private bool _gameplayEventsBound;

        private void OnEnable()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.OnStateChanged += HandleStateChanged;
            GameManager.Instance.OnScoreChanged += HandleScoreChanged;

            TryBindGameplayController();
        }

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            HandleStateChanged(GameManager.Instance.CurrentState);
            HandleScoreChanged(GameManager.Instance.CurrentScore);

            TryBindGameplayController();
        }

        private void OnDisable()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            GameManager.Instance.OnStateChanged -= HandleStateChanged;
            GameManager.Instance.OnScoreChanged -= HandleScoreChanged;

            UnbindGameplayController();
        }

        // Hook this to the "Play" button in MainMenu.
        public void OnPlayPressed()
        {
            GameManager.Instance?.StartGame();
        }

        // Hook this to the "Retry" button in Result scene.
        public void OnRetryPressed()
        {
            GameManager.Instance?.StartGame();
        }

        // Hook this to "Menu" button in Gameplay/Result scene.
        public void OnMenuPressed()
        {
            GameManager.Instance?.ReturnToMenu();
        }

        // Hook this to an "End Game" debug button or gameplay trigger.
        public void OnFinishPressed()
        {
            int finalScore = GameManager.Instance != null ? GameManager.Instance.CurrentScore : 0;
            GameManager.Instance?.EndGame(finalScore);
        }

        // Hook this to a timing submit button in Gameplay scene.
        public void OnSubmitTimingPressed()
        {
            if (gameplayController == null || timingInputField == null)
            {
                return;
            }

            if (!float.TryParse(timingInputField.text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                UpdateFeedbackText(false, "Invalid timing value. Example: 1.0");
                return;
            }

            gameplayController.SubmitTiming(value);
        }

        // Hook this to a heat confirm button in Gameplay scene.
        public void OnSubmitHeatPressed()
        {
            if (gameplayController == null || heatSlider == null)
            {
                return;
            }

            gameplayController.SubmitHeat(heatSlider.value);
        }

        private void HandleStateChanged(GameState state)
        {
            if (menuPanel != null)
            {
                menuPanel.SetActive(state == GameState.Menu);
            }

            if (gameplayPanel != null)
            {
                gameplayPanel.SetActive(state == GameState.Playing);
            }

            if (resultPanel != null)
            {
                resultPanel.SetActive(state == GameState.Result);
            }
        }

        private void HandleScoreChanged(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }

            if (resultScoreText != null)
            {
                resultScoreText.text = $"Final Score: {score}";
            }
        }

        private void TryBindGameplayController()
        {
            if (gameplayController == null)
            {
                gameplayController = GameplayController.Instance;
            }

            if (gameplayController == null || _gameplayEventsBound)
            {
                return;
            }

            gameplayController.OnStepChanged += HandleStepChanged;
            gameplayController.OnFeedback += HandleGameplayFeedback;
            _gameplayEventsBound = true;

            if (gameplayController.CurrentStep != null)
            {
                HandleStepChanged(
                    gameplayController.CurrentStep,
                    gameplayController.CurrentStepNumber,
                    gameplayController.TotalSteps);
            }
        }

        private void UnbindGameplayController()
        {
            if (gameplayController == null || !_gameplayEventsBound)
            {
                return;
            }

            gameplayController.OnStepChanged -= HandleStepChanged;
            gameplayController.OnFeedback -= HandleGameplayFeedback;
            _gameplayEventsBound = false;
        }

        private void HandleStepChanged(RecipeStep step, int stepNumber, int totalSteps)
        {
            if (currentStepText == null || step == null)
            {
                return;
            }

            currentStepText.text = $"Step {stepNumber}/{totalSteps}: {step.GetInstruction()}";
        }

        private void HandleGameplayFeedback(bool isSuccess, string message)
        {
            UpdateFeedbackText(isSuccess, message);
        }

        private void UpdateFeedbackText(bool isSuccess, string message)
        {
            if (feedbackText == null)
            {
                return;
            }

            feedbackText.text = isSuccess ? $"OK: {message}" : $"Error: {message}";
        }
    }
}
