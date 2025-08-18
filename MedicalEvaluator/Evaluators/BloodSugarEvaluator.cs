using MedicalEvaluator.Models;
using MedicalEvaluator.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Evaluators
{
    public class BloodSugarEvaluator : IEvaluator
    {
        public Finding Evaluate(Client client, Guidelines g)
        {
            var value = client.MedicalData.Bloodwork.BloodSugar;
            return EvaluatorUtils.GradeNumeric("Blood Sugar", value, g.BloodSugar);
        }
    }
}
