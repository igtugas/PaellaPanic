using System;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // Add this to a Gameplay scene object and optionally bind a UI slider to OnHeatValueChanged.
    public class HeatController : MonoBehaviour
    {
        [Header("Heat Motion")]
        [SerializeField] private float minHeat = 0f;
        [SerializeField] private float maxHeat = 1f;
        [SerializeField] private float movementSpeed = 0.6f;

        [Header("Evaluation")]
        [Tooltip("Helpful zone where outcomes can be considered 'good' if close enough.")]
        [SerializeField] private Vector2 optimalHeatZone = new Vector2(0.35f, 0.75f);
        [Range(0.1f, 1f)]
        [SerializeField] private float perfectToleranceMultiplier = 0.5f;

        private float _currentHeat;
        private float _direction = 1f;

        public float CurrentHeat => _currentHeat;
        public event Action<float> OnHeatValueChanged;

        private void Start()
        {
            ResetHeat();
        }

        private void Update()
        {
            AdvanceHeat(Time.deltaTime);
        }

        public void ResetHeat()
        {
            _currentHeat = Mathf.Clamp(minHeat, minHeat, maxHeat);
            _direction = 1f;
            NotifyHeatChanged();
        }

        public HeatEvaluationResult EvaluateSubmission(RecipeStep currentStep)
        {
            if (currentStep == null)
            {
                return new HeatEvaluationResult(
                    StepEvaluationGrade.Invalid,
                    _currentHeat,
                    0f,
                    "No active step to validate heat.");
            }

            if (currentStep.StepType != RecipeActionType.Heat)
            {
                return new HeatEvaluationResult(
                    StepEvaluationGrade.Invalid,
                    _currentHeat,
                    0f,
                    "Heat input rejected: current step is not Heat.");
            }

            float zoneMin = Mathf.Min(optimalHeatZone.x, optimalHeatZone.y);
            float zoneMax = Mathf.Max(optimalHeatZone.x, optimalHeatZone.y);
            float target = Mathf.Clamp(currentStep.ExpectedHeatLevel, minHeat, maxHeat);
            float tolerance = Mathf.Max(0.01f, currentStep.HeatTolerance);
            float perfectTolerance = tolerance * Mathf.Clamp(perfectToleranceMultiplier, 0.1f, 1f);
            float delta = Mathf.Abs(_currentHeat - target);
            bool insideOptimalZone = _currentHeat >= zoneMin && _currentHeat <= zoneMax;

            if (delta <= perfectTolerance && insideOptimalZone)
            {
                return new HeatEvaluationResult(
                    StepEvaluationGrade.Perfect,
                    _currentHeat,
                    target,
                    $"Perfect heat ({_currentHeat:0.00})");
            }

            if (delta <= tolerance || insideOptimalZone)
            {
                return new HeatEvaluationResult(
                    StepEvaluationGrade.Good,
                    _currentHeat,
                    target,
                    $"Good heat ({_currentHeat:0.00})");
            }

            return new HeatEvaluationResult(
                StepEvaluationGrade.Bad,
                _currentHeat,
                target,
                $"Bad heat ({_currentHeat:0.00}); target {target:0.00}");
        }

        private void AdvanceHeat(float deltaTime)
        {
            float range = maxHeat - minHeat;
            if (range <= 0.0001f)
            {
                _currentHeat = minHeat;
                NotifyHeatChanged();
                return;
            }

            _currentHeat += _direction * movementSpeed * deltaTime;

            if (_currentHeat >= maxHeat)
            {
                _currentHeat = maxHeat;
                _direction = -1f;
            }
            else if (_currentHeat <= minHeat)
            {
                _currentHeat = minHeat;
                _direction = 1f;
            }

            NotifyHeatChanged();
        }

        private void NotifyHeatChanged()
        {
            OnHeatValueChanged?.Invoke(_currentHeat);
        }
    }
}
