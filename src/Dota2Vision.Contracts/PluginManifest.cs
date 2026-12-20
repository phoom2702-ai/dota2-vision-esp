namespace Dota2Vision.Contracts;

public sealed class PluginManifest
{
    public string Id { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public string EntryType { get; init; } = "";
    public string Assembly { get; init; } = "";
    public string Version { get; init; } = "0.0.1";
    public bool Enabled { get; init; } = true;
    public Dictionary<string, string> Options { get; init; } = new();
}