using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides graph operations on WallGraph structures: hit-testing, edge subdivision,
/// node addition/removal, and graph manipulation.
/// </summary>
public interface IWallGraphService
{
    /// <summary>
    /// Finds the edge closest to the given world position within a threshold distance.
    /// Returns null if no edge is within range.
    /// </summary>
    WallEdge? HitTestEdge(WallGraph graph, Point worldPos, double thresholdPx);

    /// <summary>
    /// Finds the node closest to the given world position within a threshold distance.
    /// Returns null if no node is within range.
    /// </summary>
    WallNode? HitTestNode(WallGraph graph, Point worldPos, double thresholdPx);

    /// <summary>
    /// Subdivides an edge at the given position, creating a new node that splits
    /// the edge into two edges joined at the new node.
    /// Before: n1 ──── e1 ──── n2
    /// After:  n1 ── e1 ── n3 ── e2 ── n2
    /// </summary>
    WallNode SubdivideEdge(WallGraph graph, string edgeId, Point position);

    /// <summary>
    /// Adds a node to the graph and connects it to an existing node (branching).
    /// </summary>
    WallNode AddNodeConnectedTo(WallGraph graph, string targetNodeId, Point position);

    /// <summary>
    /// Removes a node and repairs edges (reconnection or edge removal for degree-2).
    /// </summary>
    void RemoveNode(WallGraph graph, string nodeId);

    /// <summary>
    /// Gets the degree (number of connected edges) of a node in the graph.
    /// </summary>
    int GetNodeDegree(WallGraph graph, string nodeId);

    /// <summary>
    /// Gets all edges connected to a specific node.
    /// </summary>
    IReadOnlyList<WallEdge> GetEdgesForNode(WallGraph graph, string nodeId);

    /// <summary>
    /// Gets the other endpoint of an edge given one endpoint.
    /// </summary>
    string GetOtherNodeId(WallEdge edge, string nodeId);

    /// <summary>
    /// Calculates the closest point on an edge to a given world position.
    /// </summary>
    Point ClosestPointOnEdge(WallGraph graph, string edgeId, Point worldPos);

    /// <summary>
    /// Calculates the distance from a world position to an edge.
    /// </summary>
    double DistanceToEdge(WallGraph graph, string edgeId, Point worldPos);
}