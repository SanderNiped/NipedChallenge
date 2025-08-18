using MedicalEvaluator.Models;
using MedicalEvaluator.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Evaluators
{
    public class StressEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var actual = client.MedicalData.Questionnaire.StressLevels;
            return EvaluatorUtils.GradeExact("Stress", actual, g.StressLevels);
        }
    }
}
