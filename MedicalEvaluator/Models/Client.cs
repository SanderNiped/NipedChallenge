using MedicalEvaluator.Evaluators;
using MedicalEvaluator.Models.MedicalEvaluator.Models;

namespace MedicalEvaluator.Models
{
    public enum RiskLevel { Optimal, NeedsAttention, SeriousIssue }

    public sealed record Finding(string Metric, string Detail, RiskLevel Risk);

    public sealed record ClientReport(string ClientId, string ClientName, int Age, RiskLevel OverallRisk, IReadOnlyList<Finding> Findings);

    public sealed class Client
    {
        public string Id { get; init; } = "";
        public string Name { get; init; } = "";
        public string DateOfBirth { get; init; } = "";
        public string Gender { get; init; } = "";
        public MedicalData MedicalData { get; init; } = default!;

        public ClientReport GenerateReport(Guidelines g, IEnumerable<IEvaluator> evaluators)
        {
            var findings = evaluators.Select(e => e.Evaluate(this, g)).ToList();
            var overall = findings.MaxBy(x => (int)x.Risk)!.Risk;

            var dob = DateOnly.Parse(DateOfBirth);
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dob.Year - (new DateOnly(today.Year, dob.Month, dob.Day) > today ? 1 : 0);

            return new ClientReport(Id, Name, age, overall, findings);
        }
    }
}
