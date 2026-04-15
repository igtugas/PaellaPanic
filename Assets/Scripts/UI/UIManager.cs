using PaellaPanic.Core;
using PaellaPanic.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace PaellaPanic.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels (Optional)")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject gameplayPanel;
        [SerializeField] private GameObject resultPanel;

        [Header("Labels (Optional)")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text resultScoreText;
        [SerializeField] private Text currentStepText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private Text heatValueText;
        [SerializeField] private Text timingValueText;

        [Header("Step-Specific UI (Optional)")]
        [SerializeField] private GameObject heatUiRoot;
        [SerializeField] private GameObject timingUiRoot;
        [SerializeField] private Slider heatValueSlider;
        [SerializeField] private Slider timingValueSlider;

        [Header("Gameplay References (Optional)")]
        [SerializeField] private GameplayController gameplayController;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private HeatController heatController;
        [SerializeField] private TimingController timingController;

        private bool _gameplayBound;
        private bool _scoreBound;
        private bool _heatBound;
        private bool _timingBound;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                // Fallback channel in case ScoreManager isn't available in a scene.
                GameManager.Instance.OnScoreChanged += HandleGameManagerScoreChanged;
            }

            TryBindGameplayController();
            TryBindScoreManager();
            TryBindHeatController();
            TryBindTimingController();
        }

        private void Start()
        {
            TryBindGameplayController();
            TryBindScoreManager();
            TryBindHeatController();
            TryBindTimingController();

            if (GameManager.Instance != null)
            {
                HandleStateChanged(GameManager.Instance.CurrentState);
            }

            if (scoreManager != null)
            {
                UpdateScoreText(scoreManager.CurrentScore);
            }
            else if (GameManager.Instance != null)
            {
                UpdateScoreText(GameManager.Instance.CurrentScore);
            }

            if (gameplayController != null && gameplayController.CurrentStep != null)
            {
                HandleStepChanged(
                    gameplayController.CurrentStep,
                    gameplayController.CurrentStepNumber,
                    gameplayController.TotalSteps);
            }
            else
            {
                ToggleStepUi(null);
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
                GameManager.Instance.OnScoreChanged -= HandleGameManagerScoreChanged;
            }

            UnbindGameplayController();
            UnbindScoreManager();
            UnbindHeatController();
            UnbindTimingController();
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

        // Hook this to a timing submit button. UI only forwards input.
        public void OnSubmitTimingPressed()
        {
            gameplayController?.SubmitTiming();
        }

        // Hook this to a heat submit button. UI only forwards input.
        public void OnSubmitHeatPressed()
        {
            gameplayController?.SubmitHeat();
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

        private void HandleGameManagerScoreChanged(int score)
        {
            if (!_scoreBound)
            {
                UpdateScoreText(score);
            }
        }

        private void HandleScoreChanged(int score, int delta, string reason)
        {
            UpdateScoreText(score);
        }

        private void HandleStepChanged(RecipeStep step, int stepNumber, int totalSteps)
        {
            if (currentStepText != null && step != null)
            {
                currentStepText.text = $"Step {stepNumber}/{totalSteps}: {step.GetInstruction()}";
            }

            ToggleStepUi(step);
        }

        private void HandleGameplayFeedback(bool isSuccess, string message)
        {
            if (feedbackText == null)
            {
                return;
            }

            feedbackText.text = isSuccess ? $"OK: {message}" : $"Error: {message}";
        }

        private void HandleHeatValueChanged(float value)
        {
            if (heatValueSlider != null)
            {
                heatValueSlider.value = value;
            }

            if (heatValueText != null)
            {
                heatValueText.text = $"Heat: {value:0.00}";
            }
        }

        private void HandleTimingValueChanged(float value)
        {
            if (timingValueSlider != null)
            {
                timingValueSlider.value = value;
            }

            if (timingValueText != null)
            {
                timingValueText.text = $"Timing: {value:0.00}";
            }
        }

        private void UpdateScoreText(int score)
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

        private void ToggleStepUi(RecipeStep step)
        {
            bool showHeat = step != null && step.StepType == RecipeActionType.Heat;
            bool showTiming = step != null && step.StepType == RecipeActionType.Timing;

            if (heatUiRoot != null)
            {
                heatUiRoot.SetActive(showHeat);
            }

            if (timingUiRoot != null)
            {
                timingUiRoot.SetActive(showTiming);
            }
        }

        private void TryBindGameplayController()
        {
            if (gameplayController == null)
            {
                gameplayController = GameplayController.Instance;
            }

            if (gameplayController == null || _gameplayBound)
            {
                return;
            }

            gameplayController.OnStepChanged += HandleStepChanged;
            gameplayController.OnFeedback += HandleGameplayFeedback;
            _gameplayBound = true;
        }

        private void TryBindScoreManager()
        {
            if (scoreManager == null && gameplayController != null)
            {
                scoreManager = gameplayController.ScoreManager;
            }

            if (scoreManager == null)
            {
                scoreManager = ScoreManager.Instance;
            }

            if (scoreManager == null || _scoreBound)
            {
                return;
            }

            scoreManager.OnScoreChanged += HandleScoreChanged;
            _scoreBound = true;
        }

        private void TryBindHeatController()
        {
            if (heatController == null && gameplayController != null)
            {
                heatController = gameplayController.HeatController;
            }

            if (heatController == null || _heatBound)
            {
                return;
            }

            if (heatValueSlider != null)
            {
                heatValueSlider.minValue = 0f;
                heatValueSlider.maxValue = 1f;
                heatValueSlider.interactable = false;
            }

            heatController.OnHeatValueChanged += HandleHeatValueChanged;
            _heatBound = true;
            HandleHeatValueChanged(heatController.CurrentHeat);
        }

        private void TryBindTimingController()
        {
            if (timingController == null && gameplayController != null)
            {
                timingController = gameplayController.TimingController;
            }

            if (timingController == null || _timingBound)
            {
                return;
            }

            if (timingValueSlider != null)
            {
                timingValueSlider.minValue = 0f;
                timingValueSlider.maxValue = 1f;
                timingValueSlider.interactable = false;
            }

            timingController.OnTimingValueChanged += HandleTimingValueChanged;
            _timingBound = true;
            HandleTimingValueChanged(timingController.CurrentTiming);
        }

        private void UnbindGameplayController()
        {
            if (gameplayController == null || !_gameplayBound)
            {
                return;
            }

            gameplayController.OnStepChanged -= HandleStepChanged;
            gameplayController.OnFeedback -= HandleGameplayFeedback;
            _gameplayBound = false;
        }

        private void UnbindScoreManager()
        {
            if (scoreManager == null || !_scoreBound)
            {
                return;
            }

            scoreManager.OnScoreChanged -= HandleScoreChanged;
            _scoreBound = false;
        }

        private void UnbindHeatController()
        {
            if (heatController == null || !_heatBound)
            {
                return;
            }

            heatController.OnHeatValueChanged -= HandleHeatValueChanged;
            _heatBound = false;
        }

        private void UnbindTimingController()
        {
            if (timingController == null || !_timingBound)
            {
                return;
            }

            timingController.OnTimingValueChanged -= HandleTimingValueChanged;
            _timingBound = false;
        }
    }
}
