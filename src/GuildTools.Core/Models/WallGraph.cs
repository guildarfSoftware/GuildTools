namespace GuildTools.Core.Models;

public sealed class WallGraph
{
    public List<WallNode> Nodes { get; init; } = new();
    public List<WallEdge> Edges { get; init; } = new();
}

public sealed class WallNode
{
    public string Id { get; init; } = string.Empty;
    public Point Position { get; init; }
}

public sealed class WallEdge
{
    public string Id { get; init; } = string.Empty;
    public string StartNodeId { get; init; } = string.Empty;
    public string EndNodeId { get; init; } = string.Empty;
}
