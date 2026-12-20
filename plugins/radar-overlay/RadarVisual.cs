using Dota2Vision.Contracts;
using Dota2Vision.Contracts.Models;

namespace Dota2Vision.Plugin.RadarOverlay;

/// <summary>
/// Draws a minimap-style radar in the top-left corner showing every
/// hero the memory reader could resolve this tick, even fog-of-war ones.
/// </summary>
public sealed class RadarVisual : IOverlayVisual
{
    public string Name => "plugin.radar";
    public string Author => "community";
    public string Version => "0.2.4";

    private const int RadarSize = 220;
    private const int RadarMargin = 12;

    public void Initialize(OverlayContext context) { }

    public void RenderFrame(OverlayContext ctx, EntitySnapshot snapshot)
    {
        var x0 = RadarMargin;
        var y0 = RadarMargin;

        foreach (var hero in snapshot.Heroes)
        {
            var rx = x0 + (int)((hero.WorldPosition.X + 8000f) / 16000f * RadarSize);
            var ry = y0 + (int)((hero.WorldPosition.Y + 8000f) / 16000f * RadarSize);
            var color = hero.Team == 2 ? 0xFF3355 : 0x33FF55;
            _ = (rx, ry, color);
        }
    }

    public void Shutdown() { }
}