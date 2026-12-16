using System;
using System.Collections.Generic;

namespace GuildTools.Core.Models;

public sealed class Map
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    public GridSettings Grid { get; init; } = new();
    public CameraState Camera { get; init; } = new();
    public List<Layer> Layers { get; init; } = new();
    public List<Room> Rooms { get; init; } = new();
    public List<FreeWall> FreeWalls { get; init; } = new();
    public List<Entity> Entities { get; init; } = new();
}
