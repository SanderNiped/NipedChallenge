using System.Text.RegularExpressions;
using MedicalEvaluator.Models;

namespace MedicalEvaluator.Evaluators
{
    /// <summary>
    /// Heuristic sleep evaluator:
    /// - SeriousIssue: hours < 5 OR contains "severe"
    /// - NeedsAttention: hours in [5,6] OR mentions "frequent" disturbance
    /// - Optimal: hours in [7,9] AND mentions "restful"
    /// - Otherwise: NeedsAttention (conservative)
    /// </summary>
    public class SleepEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var actual = client.MedicalData.Questionnaire.SleepQuality ?? string.Empty;
            var hours = ExtractHours(actual); // e.g., "6 hours, frequent disturbances" -> 6.0

            var text = actual.ToLowerInvariant();
            bool hasSevere = text.Contains("severe");
            bool hasRestful = text.Contains("restful");
            bool hasDisturb = text.Contains("disturb");
            bool hasFrequent = text.Contains("frequent");

            // Serious if very low hours or explicitly severe
            if (hasSevere || (hours.HasValue && hours.Value < 5.0))
                return new Finding("Sleep", actual, RiskLevel.SeriousIssue);

            // Needs attention if 5–6 hours or frequent disturbances
            if ((hours is >= 5.0 and <= 6.0) || (hasDisturb && hasFrequent))
                return new Finding("Sleep", actual, RiskLevel.NeedsAttention);

            // Optimal if 7–9 hours and restful
            if ((hours is >= 7.0 and <= 9.0) && hasRestful)
                return new Finding("Sleep", actual, RiskLevel.Optimal);

            // If we can’t categorize perfectly, be conservative
            return new Finding("Sleep", actual, RiskLevel.NeedsAttention);
        }

        private static double? ExtractHours(string s)
        {
            // captures first number before "hour" (supports "6", "6.5")
            var m = Regex.Match(s, @"(?<!\d)(\d+(?:\.\d+)?)\s*hour", RegexOptions.IgnoreCase);
            return m.Success && double.TryParse(m.Groups[1].Value, out var val) ? val : null;
        }
    }
}
