using MedicalEvaluator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalEvaluator.Evaluators
{
    /// <summary>
    /// Contract for all evaluators: they take a client + guidelines and return one finding.
    /// Keeps evaluation logic pluggable and testable in isolation.
    /// </summary>
    public interface IEvaluator
    {
        Finding Evaluate(Client client, Guidelines g);
    }
}
