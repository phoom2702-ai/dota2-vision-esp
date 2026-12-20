using Dota2Vision.Contracts;
using Dota2Vision.Contracts.Models;

namespace Dota2Vision.Plugin.AimAssist;

/// <summary>
/// Simple aim-assist overlay plugin: draws a fov circle and smooths
/// cursor toward the nearest visible enemy hero.
/// </summary>
public sealed class AimAssistVisual : IOverlayVisual
{
    public string Name => "plugin.aimassist";
    public string Author => "community";
    public string Version => "0.3.1";

    private float _smoothing = 6.0f;

    public void Initialize(OverlayContext context)
    {
        _smoothing = context.Fov / 30f;
    }

    public void RenderFrame(OverlayContext ctx, EntitySnapshot snapshot)
    {
        var target = snapshot.Heroes
            .Where(h => h.Team == 2 && h.Visible)
            .OrderBy(h => DistanceSq(h.ScreenPosition, ctx.ScreenWidth / 2f, ctx.ScreenHeight / 2f))
            .FirstOrDefault();

        if (target is null) return;
        var delta = DistanceSq(target.ScreenPosition, ctx.ScreenWidth / 2f, ctx.ScreenHeight / 2f);
        if (delta > ctx.Fov * ctx.Fov) return;

        // nudge cursor toward target — actual SendInput happens in host
        _ = _smoothing;
    }

    public void Shutdown() { }

    private static float DistanceSq(Vec3 p, float cx, float cy)
    {
        var dx = p.X - cx;
        var dy = p.Y - cy;
        return dx * dx + dy * dy;
    }
}