using System.Text.Json;

namespace DeltaWorkspace;

public sealed record WorkspaceSummary(string WorkspaceName, int EntryCount, List<string> Warnings);

public static class LuauValidator
{
    public static WorkspaceSummary ValidateProfile(string jsonPath)
    {
        string raw = File.ReadAllText(jsonPath);
        using var doc = JsonDocument.Parse(raw);
        var root = doc.RootElement;

        string wsName = root.TryGetProperty("workspace_name", out var w) ? (w.GetString() ?? "default") : "default";
        var warnings = new List<string>();
        int count = 0;

        if (root.TryGetProperty("profiles", out var profiles) && profiles.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in profiles.EnumerateArray())
            {
                count++;
                string? id = item.TryGetProperty("id", out var idEl) ? idEl.GetString() : null;
                string? entry = item.TryGetProperty("entry", out var enEl) ? enEl.GetString() : null;
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(entry))
                {
                    warnings.Add($"Profile #{count} is missing required id or entry field");
                }
            }
        }
        else
        {
            warnings.Add("Missing profiles array in workspace manifest");
        }

        return new WorkspaceSummary(wsName, count, warnings);
    }
}
