using System;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // Add this to a Gameplay scene object and optionally bind a UI slider to OnTimingValueChanged.
    public class TimingController : MonoBehaviour
    {
        [Header("Timing Motion")]
        [SerializeField] private float movementSpeed = 0.9f;

        [Header("Timing Zones (0..1)")]
        [SerializeField] private Vector2 targetTimingZone = new Vector2(0f, 1f);
        [Range(0.01f, 0.5f)]
        [SerializeField] private float perfectWindow = 0.05f;
        [Range(0.01f, 0.5f)]
        [SerializeField] private float acceptableWindow = 0.15f;

        private float _currentTiming;
        private float _direction = 1f;

        public float CurrentTiming => _currentTiming;
        public event Action<float> OnTimingValueChanged;

        private void Start()
        {
            ResetTiming();
        }

        private void Update()
        {
            AdvanceTiming(Time.deltaTime);
        }

        public void ResetTiming()
        {
            float min = Mathf.Min(targetTimingZone.x, targetTimingZone.y);
            float max = Mathf.Max(targetTimingZone.x, targetTimingZone.y);
            _currentTiming = Mathf.Lerp(min, max, 0.5f);
            _direction = 1f;
            NotifyTimingChanged();
        }

        public TimingEvaluationResult EvaluateSubmission(RecipeStep currentStep)
        {
            if (currentStep == null)
            {
                return new TimingEvaluationResult(
                    StepEvaluationGrade.Invalid,
                    _currentTiming,
                    0f,
                    "No active step to validate timing.");
            }

            if (currentStep.StepType != RecipeActionType.Timing)
            {
                return new TimingEvaluationResult(
                    StepEvaluationGrade.Invalid,
                    _currentTiming,
                    0f,
                    "Timing input rejected: current step is not Timing.");
            }

            float zoneMin = Mathf.Min(targetTimingZone.x, targetTimingZone.y);
            float zoneMax = Mathf.Max(targetTimingZone.x, targetTimingZone.y);
            float target = Mathf.Clamp01(currentStep.ExpectedTimingValue);
            target = Mathf.Clamp(target, zoneMin, zoneMax);

            float perfect = Mathf.Max(0.01f, perfectWindow);
            float acceptable = Mathf.Max(perfect, acceptableWindow);
            float delta = Mathf.Abs(_currentTiming - target);

            if (delta <= perfect)
            {
                return new TimingEvaluationResult(
                    StepEvaluationGrade.Perfect,
                    _currentTiming,
                    target,
                    $"Perfect timing ({_currentTiming:0.00})");
            }

            if (delta <= acceptable)
            {
                return new TimingEvaluationResult(
                    StepEvaluationGrade.Good,
                    _currentTiming,
                    target,
                    $"Good timing ({_currentTiming:0.00})");
            }

            return new TimingEvaluationResult(
                StepEvaluationGrade.Bad,
                _currentTiming,
                target,
                $"Bad timing ({_currentTiming:0.00}); target {target:0.00}");
        }

        private void AdvanceTiming(float deltaTime)
        {
            float min = Mathf.Min(targetTimingZone.x, targetTimingZone.y);
            float max = Mathf.Max(targetTimingZone.x, targetTimingZone.y);
            float range = max - min;

            if (range <= 0.0001f)
            {
                _currentTiming = min;
                NotifyTimingChanged();
                return;
            }

            _currentTiming += _direction * movementSpeed * deltaTime;

            if (_currentTiming >= max)
            {
                _currentTiming = max;
                _direction = -1f;
            }
            else if (_currentTiming <= min)
            {
                _currentTiming = min;
                _direction = 1f;
            }

            NotifyTimingChanged();
        }

        private void NotifyTimingChanged()
        {
            OnTimingValueChanged?.Invoke(_currentTiming);
        }
    }
}
