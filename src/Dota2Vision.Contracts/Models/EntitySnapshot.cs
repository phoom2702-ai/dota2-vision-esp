namespace Dota2Vision.Contracts.Models;

public readonly record struct Vec3(float X, float Y, float Z);

public sealed class HeroEntity
{
    public int Index { get; init; }
    public string Name { get; init; } = "";
    public int Team { get; init; }
    public int Health { get; init; }
    public int MaxHealth { get; init; }
    public Vec3 WorldPosition { get; init; }
    public Vec3 ScreenPosition { get; set; }
    public bool Visible { get; set; }
}

public sealed class EntitySnapshot
{
    public IReadOnlyList<HeroEntity> Heroes { get; init; } = Array.Empty<HeroEntity>();
    public long TimestampMs { get; init; }
}