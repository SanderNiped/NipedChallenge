using MedicalEvaluator.Models;
using MedicalEvaluator.Services;
using MedicalEvaluator.Evaluators;

// Project root to locate Data folder
var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\"));
var dataDir = Path.Combine(projectRoot, "Data");

if (!Directory.Exists(dataDir))
{
    Console.WriteLine("Data folder not found. Make sure Data/clientData.json and Data/medicalGuidelines.json exist.");
    return;
}

// Load clients + guidelines
var (clients, guidelines) = ReportGenerator.LoadFromDataFolder(dataDir);

// Register all evaluators in one place
var evaluators = new List<IEvaluator>
{
    new CholesterolTotalEvaluator(),
    new BloodPressureEvaluator(),
    new BloodSugarEvaluator(),
    new ExerciseEvaluator(),
    new SleepEvaluator(),
    new StressEvaluator(),
    new DietEvaluator()
};

// Lookup clients by name
var byName = clients.ToDictionary(c => c.Name.Trim(), c => c, StringComparer.OrdinalIgnoreCase);

Console.WriteLine("Medical Reporting");
Console.WriteLine("Type a client's full name to get their report. Type 'exit' to quit.\n");

while (true)
{
    Console.Write("Name> ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (!byName.TryGetValue(input, out var client))
    {
        var suggestions = clients
            .Select(c => c.Name)
            .Where(n => n.Contains(input, StringComparison.OrdinalIgnoreCase))
            .Take(5)
            .ToList();

        Console.WriteLine("Client not found.");
        if (suggestions.Count > 0)
            Console.WriteLine("Did you mean: " + string.Join(", ", suggestions));
        continue;
    }

    var report = client.GenerateReport(guidelines, evaluators);
    PrintReport(report);
}

static void PrintReport(ClientReport r)
{
    Console.WriteLine($"\n=== {r.ClientName} (Age {r.Age}) — Overall: {r.OverallRisk} ===");
    foreach (var f in r.Findings)
        Console.WriteLine($"- {f.Metric,-24} {f.Risk,-15} | {f.Detail}");
    Console.WriteLine();
}
