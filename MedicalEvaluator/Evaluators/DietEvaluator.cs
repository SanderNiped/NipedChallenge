using MedicalEvaluator.Models;
using MedicalEvaluator.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Evaluators
{
    public class DietEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var actual = client.MedicalData.Questionnaire.DietQuality;
            return EvaluatorUtils.GradeExact("Diet", actual, g.DietQuality);
        }
    }
}
