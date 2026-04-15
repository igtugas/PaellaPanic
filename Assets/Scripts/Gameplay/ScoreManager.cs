using System;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // Add this to the same persistent "Systems" object used by GameManager, or let GameplayController auto-create it.
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        [Header("Match Start")]
        [SerializeField] private int startScore = 100;

        [Header("Penalties")]
        [SerializeField] private int wrongIngredientPenalty = 8;
        [SerializeField] private int wrongTimingPenalty = 6;
        [SerializeField] private int badHeatPenalty = 6;
        [SerializeField] private int criticalErrorPenalty = 10;

        [Header("Bonuses")]
        [SerializeField] private int correctIngredientBonus = 4;
        [SerializeField] private int perfectTimingBonus = 8;
        [SerializeField] private int perfectHeatBonus = 8;

        public int CurrentScore { get; private set; }
        public event Action<int, int, string> OnScoreChanged;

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

        public void ResetForMatch()
        {
            SetScore(startScore, "Match reset");
        }

        public void ApplyCorrectIngredientBonus()
        {
            ApplyDelta(Mathf.Abs(correctIngredientBonus), "Correct ingredient");
        }

        public void ApplyWrongIngredientPenalty()
        {
            ApplyDelta(-Mathf.Abs(wrongIngredientPenalty), "Wrong ingredient");
        }

        public void ApplyPerfectTimingBonus()
        {
            ApplyDelta(Mathf.Abs(perfectTimingBonus), "Perfect timing");
        }

        public void ApplyWrongTimingPenalty()
        {
            ApplyDelta(-Mathf.Abs(wrongTimingPenalty), "Bad timing");
        }

        public void ApplyPerfectHeatBonus()
        {
            ApplyDelta(Mathf.Abs(perfectHeatBonus), "Perfect heat");
        }

        public void ApplyBadHeatPenalty()
        {
            ApplyDelta(-Mathf.Abs(badHeatPenalty), "Bad heat");
        }

        public void ApplyCriticalErrorPenalty(string reason)
        {
            ApplyDelta(-Mathf.Abs(criticalErrorPenalty), $"Critical error: {reason}");
        }

        private void ApplyDelta(int delta, string reason)
        {
            int previous = CurrentScore;
            int next = Mathf.Max(0, previous + delta);
            CurrentScore = next;

            int appliedDelta = CurrentScore - previous;
            OnScoreChanged?.Invoke(CurrentScore, appliedDelta, reason);
            Debug.Log($"[Paella Panic] Score {previous} -> {CurrentScore} ({appliedDelta:+#;-#;0}) | {reason}");
        }

        private void SetScore(int value, string reason)
        {
            int previous = CurrentScore;
            CurrentScore = Mathf.Max(0, value);
            int delta = CurrentScore - previous;
            OnScoreChanged?.Invoke(CurrentScore, delta, reason);
            Debug.Log($"[Paella Panic] Score reset to {CurrentScore} | {reason}");
        }
    }
}
