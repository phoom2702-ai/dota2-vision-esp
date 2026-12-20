using System.Text.Json;
using Dota2Vision.Contracts;

namespace Dota2Vision.PluginLoader;

public static class ManifestScanner
{
    private static readonly JsonSerializerOptions Opts = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip
    };

    public static IEnumerable<PluginManifest> Scan(string root)
    {
        if (!Directory.Exists(root)) yield break;
        foreach (var file in Directory.EnumerateFiles(root, "*.plugin.json", SearchOption.AllDirectories))
        {
            PluginManifest? manifest = null;
            try
            {
                manifest = JsonSerializer.Deserialize<PluginManifest>(File.ReadAllText(file), Opts);
            }
            catch (JsonException)
            {
                // malformed manifest — skip silently, log later
            }
            if (manifest is not null) yield return manifest;
        }
    }
}