using MedicalEvaluator.Models;
using System.Text.Json;

namespace MedicalEvaluator.Services
{
    public static class ReportGenerator
    {
        public static (IReadOnlyList<Client> Clients, Guidelines Guidelines) LoadFromDataFolder(string dataFolder)
        {
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var clientsRoot = JsonSerializer.Deserialize<ClientsRoot>(
                File.ReadAllText(Path.Combine(dataFolder, "clientData.json")), opts)!;

            var guidelinesRoot = JsonSerializer.Deserialize<GuidelinesFile>(
                File.ReadAllText(Path.Combine(dataFolder, "medicalGuidelines.json")), opts)!;

            return (clientsRoot.Clients, guidelinesRoot.Guidelines);
        }

        private sealed record ClientsRoot(List<Client> Clients);
        private sealed record GuidelinesFile(Guidelines Guidelines);
    }
}
