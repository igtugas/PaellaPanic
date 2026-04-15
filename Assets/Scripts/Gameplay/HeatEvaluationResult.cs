namespace PaellaPanic.Gameplay
{
    public struct HeatEvaluationResult
    {
        public readonly StepEvaluationGrade Grade;
        public readonly float SubmittedHeat;
        public readonly float TargetHeat;
        public readonly string Message;

        public bool IsSuccess => Grade == StepEvaluationGrade.Perfect || Grade == StepEvaluationGrade.Good;

        public HeatEvaluationResult(StepEvaluationGrade grade, float submittedHeat, float targetHeat, string message)
        {
            Grade = grade;
            SubmittedHeat = submittedHeat;
            TargetHeat = targetHeat;
            Message = message;
        }
    }
}
