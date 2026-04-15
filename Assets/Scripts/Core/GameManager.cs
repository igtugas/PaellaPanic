using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PaellaPanic.Core
{
    // Unity setup:
    // 1) Add this component to a persistent "Systems" GameObject.
    // 2) Assign SceneLoader in Inspector (or let it auto-create at runtime).
    // 3) Keep one instance across all scenes (singleton + DontDestroyOnLoad).
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private SceneLoader sceneLoader;

        public GameState CurrentState { get; private set; } = GameState.Menu;
        public int CurrentScore { get; private set; }

        public event Action<GameState> OnStateChanged;
        public event Action<int> OnScoreChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void Start()
        {
            EnsureDependencies();
            SyncStateWithScene(SceneManager.GetActiveScene().name);
        }

        public void StartGame()
        {
            ResetGame();
            SetState(GameState.Playing);
            sceneLoader.LoadGameplay();
        }

        public void EndGame(int finalScore)
        {
            CurrentScore = Mathf.Max(0, finalScore);
            OnScoreChanged?.Invoke(CurrentScore);
            SetState(GameState.Result);
            sceneLoader.LoadResult();
        }

        public void ReturnToMenu()
        {
            SetState(GameState.Menu);
            sceneLoader.LoadMainMenu();
        }

        public void AddScore(int points)
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            CurrentScore = Mathf.Max(0, CurrentScore + points);
            OnScoreChanged?.Invoke(CurrentScore);
        }

        public void ResetGame()
        {
            CurrentScore = 0;
            OnScoreChanged?.Invoke(CurrentScore);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SyncStateWithScene(scene.name);
        }

        private void SyncStateWithScene(string sceneName)
        {
            switch (sceneName)
            {
                case SceneIds.MainMenu:
                    SetState(GameState.Menu);
                    break;
                case SceneIds.Gameplay:
                    SetState(GameState.Playing);
                    break;
                case SceneIds.Result:
                    SetState(GameState.Result);
                    break;
            }
        }

        private void SetState(GameState newState)
        {
            if (CurrentState == newState)
            {
                return;
            }

            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }

        private void EnsureDependencies()
        {
            if (sceneLoader != null)
            {
                return;
            }

            sceneLoader = SceneLoader.Instance;
            if (sceneLoader == null)
            {
                GameObject loaderObject = new GameObject(nameof(SceneLoader));
                sceneLoader = loaderObject.AddComponent<SceneLoader>();
            }
        }
    }
}
