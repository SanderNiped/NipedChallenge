using MedicalEvaluator.Models;

namespace MedicalEvaluator.Evaluators
{
    /// <summary>
    /// BP rules (per your JSON):
    ///   seriousIssue: systolic >=130 OR diastolic >=80
    ///   needsAttention: systolic 120–129 AND diastolic <80
    ///   otherwise: optimal
    /// </summary>
    public class BloodPressureEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var bp = client.MedicalData.Bloodwork.BloodPressure;
            var rule = g.BloodPressure;

            // Defensive: if guideline node missing, don't crash
            if (rule is null)
                return new Finding("Blood Pressure", $"{bp.Systolic}/{bp.Diastolic} mmHg (no rules)", RiskLevel.Optimal);

            // ---- Serious: systolic >=130 OR diastolic >=80 ----
            if (IsMatch(bp.Systolic, rule.SeriousIssue?.Systolic) ||
                IsMatch(bp.Diastolic, rule.SeriousIssue?.Diastolic))
            {
                return new Finding("Blood Pressure", $"{bp.Systolic}/{bp.Diastolic} mmHg", RiskLevel.SeriousIssue);
            }

            // ---- Needs attention: systolic 120–129 AND diastolic <80 ----
            if (IsMatch(bp.Systolic, rule.NeedsAttention?.Systolic) &&
                IsMatch(bp.Diastolic, rule.NeedsAttention?.Diastolic))
            {
                return new Finding("Blood Pressure", $"{bp.Systolic}/{bp.Diastolic} mmHg", RiskLevel.NeedsAttention);
            }

            // ---- Otherwise optimal ----
            return new Finding("Blood Pressure", $"{bp.Systolic}/{bp.Diastolic} mmHg", RiskLevel.Optimal);
        }

        private static bool IsMatch(int value, string? expr)
            => !string.IsNullOrWhiteSpace(expr) && RangeMatcher.Matches(value, expr);
    }
}
