using MedicalEvaluator.Models;
using MedicalEvaluator.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Evaluators
{
    /// <summary>
    /// Evaluates weekly exercise minutes against the guideline thresholds.
    /// </summary>
    public class ExerciseEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var minutes = client.MedicalData.Questionnaire.ExerciseWeeklyMinutes;

            // Adapt LifestyleGuideline → RangeGroup for the numeric grader
            var ranges = new RangeGroup(
                g.ExerciseWeeklyMinutes.Optimal,
                g.ExerciseWeeklyMinutes.NeedsAttention,
                g.ExerciseWeeklyMinutes.SeriousIssue
            );

            return EvaluatorUtils.GradeNumeric("Exercise (min/wk)", minutes, ranges);
        }
    }
}
