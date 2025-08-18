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
    /// Evaluates the client's total cholesterol against guideline ranges.
    /// </summary>
    public class CholesterolTotalEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var total = client.MedicalData.Bloodwork.Cholesterol.Total;
            return EvaluatorUtils.GradeNumeric("Cholesterol Total", total, g.Cholesterol.Total);
        }
    }
}
