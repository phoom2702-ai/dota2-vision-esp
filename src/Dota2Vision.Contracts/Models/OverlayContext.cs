namespace Dota2Vision.Contracts.Models;

public sealed class OverlayContext
{
    public required nint WindowHandle { get; init; }
    public required int ScreenWidth { get; init; }
    public required int ScreenHeight { get; init; }
    public required bool DrawBoxes { get; set; }
    public required bool DrawHealthBars { get; set; }
    public required bool DrawSnaplines { get; set; }
    public required bool DrawDistance { get; set; }
    public float Fov { get; set; } = 180f;
}