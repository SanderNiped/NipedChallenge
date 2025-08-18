namespace MedicalEvaluator.Models
{
    public sealed class Guidelines
    {
        public CholesterolGuideline Cholesterol { get; init; } = default!;
        public RangeGroup BloodSugar { get; init; } = default!;
        public BloodPressureGuideline BloodPressure { get; init; } = default!;

        // Exercise is numeric-range based in your JSON (e.g., ">=150", "75-149", "<75")
        public RangeGroup ExerciseWeeklyMinutes { get; init; } = default!;

        // These are qualitative phrases in your JSON
        public LifestyleGuideline SleepQuality { get; init; } = default!;
        public LifestyleGuideline StressLevels { get; init; } = default!;
        public LifestyleGuideline DietQuality { get; init; } = default!;
    }

    // Cholesterol has three numeric sub-metrics: total, hdl, ldl
    public sealed class CholesterolGuideline
    {
        public RangeGroup Total { get; init; } = default!;
        public RangeGroup Hdl { get; init; } = default!;
        public RangeGroup Ldl { get; init; } = default!;
    }

    // Blood pressure is defined per severity band, each with systolic/diastolic thresholds
    public sealed class BloodPressureGuideline
    {
        public Threshold Optimal { get; init; } = default!;
        public Threshold NeedsAttention { get; init; } = default!;
        public Threshold SeriousIssue { get; init; } = default!;
    }

    public sealed record Threshold(string Systolic, string Diastolic);

    // Generic groups
    public sealed record RangeGroup(string Optimal, string NeedsAttention, string SeriousIssue);
    public sealed record LifestyleGuideline(string Optimal, string NeedsAttention, string SeriousIssue);
}
