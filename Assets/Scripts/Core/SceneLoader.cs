using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PaellaPanic.Core
{
    // Unity setup:
    // Add this to the same persistent "Systems" GameObject as GameManager.
    // Scene names must match constants in SceneIds.
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private bool _isLoading;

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

        public void LoadMainMenu(Action onLoaded = null)
        {
            LoadScene(SceneIds.MainMenu, onLoaded);
        }

        public void LoadGameplay(Action onLoaded = null)
        {
            LoadScene(SceneIds.Gameplay, onLoaded);
        }

        public void LoadResult(Action onLoaded = null)
        {
            LoadScene(SceneIds.Result, onLoaded);
        }

        public void LoadScene(string sceneName, Action onLoaded = null)
        {
            if (_isLoading)
            {
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName, onLoaded));
        }

        private IEnumerator LoadSceneRoutine(string sceneName, Action onLoaded)
        {
            _isLoading = true;
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            while (!operation.isDone)
            {
                yield return null;
            }

            _isLoading = false;
            onLoaded?.Invoke();
        }
    }
}
