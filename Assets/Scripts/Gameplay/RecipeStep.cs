using System;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    [Serializable]
    public class RecipeStep
    {
        [SerializeField] private RecipeActionType stepType;

        [Header("Expected Values")]
        [SerializeField] private string expectedIngredientId;
        [SerializeField] private float expectedTimingSeconds = 1f;
        [SerializeField] private float expectedHeatLevel = 0.5f;

        [Header("Tolerances")]
        [Min(0f)]
        [SerializeField] private float timingToleranceSeconds = 0.2f;
        [Range(0f, 1f)]
        [SerializeField] private float heatTolerance = 0.1f;

        [Header("Optional Display Text")]
        [SerializeField] private string customInstruction;

        public RecipeActionType StepType => stepType;
        public string ExpectedIngredientId => expectedIngredientId;
        public float ExpectedTimingValue => expectedTimingSeconds;
        public float ExpectedHeatLevel => expectedHeatLevel;
        public float TimingTolerance => timingToleranceSeconds;
        public float HeatTolerance => heatTolerance;

        public bool ValidateIngredient(string ingredientId)
        {
            return stepType == RecipeActionType.Ingredient &&
                   string.Equals(expectedIngredientId, ingredientId, StringComparison.OrdinalIgnoreCase);
        }

        public bool ValidateTiming(float inputSeconds)
        {
            if (stepType != RecipeActionType.Timing)
            {
                return false;
            }

            return Mathf.Abs(inputSeconds - expectedTimingSeconds) <= timingToleranceSeconds;
        }

        public bool ValidateHeat(float inputHeatLevel)
        {
            if (stepType != RecipeActionType.Heat)
            {
                return false;
            }

            return Mathf.Abs(inputHeatLevel - expectedHeatLevel) <= heatTolerance;
        }

        public string GetInstruction()
        {
            if (!string.IsNullOrWhiteSpace(customInstruction))
            {
                return customInstruction;
            }

            switch (stepType)
            {
                case RecipeActionType.Ingredient:
                    return $"Add ingredient: {expectedIngredientId}";
                case RecipeActionType.Timing:
                    return $"Timing target: {expectedTimingSeconds:0.00} (+/- {timingToleranceSeconds:0.00})";
                case RecipeActionType.Heat:
                    return $"Set heat: {expectedHeatLevel:0.00} (+/- {heatTolerance:0.00})";
                default:
                    return "Complete the next cooking action";
            }
        }

        public string GetExpectedValueLabel()
        {
            switch (stepType)
            {
                case RecipeActionType.Ingredient:
                    return expectedIngredientId;
                case RecipeActionType.Timing:
                    return expectedTimingSeconds.ToString("0.00");
                case RecipeActionType.Heat:
                    return expectedHeatLevel.ToString("0.00");
                default:
                    return "N/A";
            }
        }
    }
}
