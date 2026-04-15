namespace PaellaPanic.Gameplay
{
    public struct TimingEvaluationResult
    {
        public readonly StepEvaluationGrade Grade;
        public readonly float SubmittedTiming;
        public readonly float TargetTiming;
        public readonly string Message;

        public bool IsSuccess => Grade == StepEvaluationGrade.Perfect || Grade == StepEvaluationGrade.Good;

        public TimingEvaluationResult(StepEvaluationGrade grade, float submittedTiming, float targetTiming, string message)
        {
            Grade = grade;
            SubmittedTiming = submittedTiming;
            TargetTiming = targetTiming;
            Message = message;
        }
    }
}
