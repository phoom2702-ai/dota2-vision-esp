using Dota2Vision.Contracts.Models;
using Dota2Vision.Infrastructure.ProcessMemory;
using Dota2Vision.PluginLoader;
using Dota2Vision.Render;

namespace Dota2Vision.Host;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var pluginRoot = Path.Combine(AppContext.BaseDirectory, "plugins");
        var registry = new PluginRegistry(pluginRoot);
        var count = registry.LoadAll();
        Console.WriteLine($"[host] dota2-vision-esp loaded {count} overlay plugin(s) from {pluginRoot}");

        using var reader = new DotaMemoryReader();
        if (!reader.Attach())
        {
            Console.Error.WriteLine("[host] dota2.exe not found — start the game first, then relaunch.");
            return 2;
        }

        var overlay = new OverlayWindow();
        var ctx = new OverlayContext
        {
            WindowHandle = overlay.Handle,
            ScreenWidth = 1920,
            ScreenHeight = 1080,
            DrawBoxes = true,
            DrawHealthBars = true,
            DrawSnaplines = true,
            DrawDistance = false
        };

        foreach (var visual in registry.Visuals)
            visual.Initialize(ctx);

        overlay.Run(ctx, snapshot =>
        {
            foreach (var visual in registry.Visuals)
                visual.RenderFrame(ctx, snapshot);
        });

        foreach (var visual in registry.Visuals)
            visual.Shutdown();
        return 0;
    }
}