using DeltaWorkspace;

string profilePath = "configs/workspace_profile.json";
for (int i = 0; i + 1 < args.Length; i++)
{
    if (args[i] == "--profile")
    {
        profilePath = args[i + 1];
    }
}

if (!File.Exists(profilePath))
{
    Console.Error.WriteLine($"Manifest not found: {profilePath}");
    return 1;
}

var summary = LuauValidator.ValidateProfile(profilePath);
Console.WriteLine($"DeltaWorkspace | workspace={summary.WorkspaceName} | entries={summary.EntryCount} | warnings={summary.Warnings.Count}");
foreach (var warn in summary.Warnings)
{
    Console.WriteLine($"  [WARN] {warn}");
}
return summary.Warnings.Count == 0 ? 0 : 2;
