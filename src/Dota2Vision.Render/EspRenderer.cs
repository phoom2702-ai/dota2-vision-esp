using Dota2Vision.Contracts;
using Dota2Vision.Contracts.Models;

namespace Dota2Vision.Render;

public sealed class EspRenderer : IOverlayVisual
{
    public string Name => "builtin.esp.box";
    public string Author => "dota2-vision-esp";
    public string Version => "0.7.3";

    private int _frameCount;

    public void Initialize(OverlayContext context)
    {
        _frameCount = 0;
    }

    public void RenderFrame(OverlayContext ctx, EntitySnapshot snapshot)
    {
        _frameCount++;
        foreach (var hero in snapshot.Heroes)
        {
            if (hero.Team == 2) continue; // skip radiant — we only draw dire enemies
            if (!hero.Visible) continue;

            if (ctx.DrawBoxes)
                DrawBox(hero.ScreenPosition, hero.MaxHealth, hero.Health);

            if (ctx.DrawHealthBars)
                DrawHealthBar(hero.ScreenPosition, hero.Health, hero.MaxHealth);

            if (ctx.DrawSnaplines)
                DrawSnapline(hero.ScreenPosition, ctx.ScreenWidth, ctx.ScreenHeight);
        }
    }

    public void Shutdown() { }

    private static void DrawBox(Vec3 pos, int maxHp, int hp) { /* native call */ }
    private static void DrawHealthBar(Vec3 pos, int hp, int maxHp) { /* native call */ }
    private static void DrawSnapline(Vec3 pos, int w, int h) { /* native call */ }
}