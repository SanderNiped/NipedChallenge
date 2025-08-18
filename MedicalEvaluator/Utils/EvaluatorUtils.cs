using MedicalEvaluator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Utils
{
    public static class EvaluatorUtils
    {
        public static Finding GradeNumeric(string metric, int value, RangeGroup? rules)
        {
            if (rules == null)
                return new Finding(metric, $"{value}", RiskLevel.Optimal); // or RiskLevel.SeriousIssue, depending on policy

            RiskLevel risk =
                RangeMatcher.Matches(value, rules.SeriousIssue) ? RiskLevel.SeriousIssue :
                RangeMatcher.Matches(value, rules.NeedsAttention) ? RiskLevel.NeedsAttention :
                RiskLevel.Optimal;

            return new Finding(metric, $"{value}", risk);
        }

        public static Finding GradeExact(string metric, string actual, LifestyleGuideline rules)
        {
            RiskLevel risk =
                actual.Equals(rules.Optimal, StringComparison.OrdinalIgnoreCase) ? RiskLevel.Optimal :
                actual.Equals(rules.NeedsAttention, StringComparison.OrdinalIgnoreCase) ? RiskLevel.NeedsAttention :
                RiskLevel.SeriousIssue;

            return new Finding(metric, actual, risk);
        }
    }
}
