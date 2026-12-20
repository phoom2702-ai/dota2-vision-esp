using System.Reflection;
using System.Runtime.Loader;
using Dota2Vision.Contracts;

namespace Dota2Vision.PluginLoader;

public sealed class PluginRegistry
{
    private readonly Dictionary<string, IOverlayVisual> _visuals = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _pluginRoot;

    public PluginRegistry(string pluginRoot) => _pluginRoot = pluginRoot;

    public IReadOnlyCollection<IOverlayVisual> Visuals => _visuals.Values;

    public int LoadAll()
    {
        if (!Directory.Exists(_pluginRoot)) return 0;
        var loaded = 0;

        foreach (var dll in Directory.EnumerateFiles(_pluginRoot, "Dota2Vision.Plugin.*.dll", SearchOption.TopDirectoryOnly))
        {
            try
            {
                var alc = new AssemblyLoadContext(Path.GetFileNameWithoutExtension(dll), isCollectible: true);
                var asm = alc.LoadFromAssemblyPath(Path.GetFullPath(dll));
                foreach (var t in asm.GetTypes().Where(t => !t.IsAbstract && typeof(IOverlayVisual).IsAssignableFrom(t)))
                {
                    if (Activator.CreateInstance(t) is not IOverlayVisual visual) continue;
                    _visuals[visual.Name] = visual;
                    loaded++;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[loader] skipped {dll}: {ex.Message}");
            }
        }
        return loaded;
    }

    public bool Unload(string name) => _visuals.Remove(name);
}