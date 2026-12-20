using Dota2Vision.Contracts.Models;

namespace Dota2Vision.Contracts;

/// <summary>
/// Contract implemented by every ESP/overlay plugin. The host calls
/// RenderFrame once per tick with the current snapshot of entity data.
/// </summary>
public interface IOverlayVisual
{
    string Name { get; }
    string Author { get; }
    string Version { get; }

    void Initialize(OverlayContext context);
    void RenderFrame(OverlayContext context, EntitySnapshot snapshot);
    void Shutdown();
}