using Dota2Vision.Contracts.Models;

namespace Dota2Vision.Host;

/// <summary>
/// Stub transparent overlay window. Real implementation lives in the
/// Dota2Vision.Render assembly once DXGI swap-chain hook is wired up.
/// </summary>
public sealed class OverlayWindow
{
    public nint Handle { get; private set; }
    private bool _running;

    public OverlayWindow()
    {
        Handle = (nint)0xDEADBEEF; // placeholder until real HWND is created
    }

    public void Run(OverlayContext ctx, Action<EntitySnapshot> onFrame)
    {
        _running = true;
        while (_running)
        {
            var snapshot = new EntitySnapshot
            {
                Heroes = Array.Empty<HeroEntity>(),
                TimestampMs = Environment.TickCount64
            };
            onFrame(snapshot);
            Thread.Sleep(1);
        }
    }

    public void Stop() => _running = false;
}