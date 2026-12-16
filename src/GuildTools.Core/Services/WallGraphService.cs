using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides graph operations on WallGraph structures: hit-testing, edge subdivision,
/// node addition/removal, and graph manipulation.
/// </summary>
public sealed class WallGraphService : IWallGraphService
{
    private readonly IGeometryService _geometryService;

    public WallGraphService() : this(new GeometryService())
    {
    }

    public WallGraphService(IGeometryService geometryService)
    {
        _geometryService = geometryService;
    }

    public WallEdge? HitTestEdge(WallGraph graph, Point worldPos, double thresholdPx)
    {
        WallEdge? closestEdge = null;
        var closestDistance = double.MaxValue;

        foreach (var edge in graph.Edges)
        {
            var startNode = graph.Nodes.FirstOrDefault(n => n.Id == edge.StartNodeId);
            var endNode = graph.Nodes.FirstOrDefault(n => n.Id == edge.EndNodeId);

            if (startNode.Id == null || endNode.Id == null)
                continue;

            var distance = _geometryService.DistanceToSegment(
                worldPos,
                startNode.Position,
                endNode.Position
            );

            if (distance < closestDistance && distance <= thresholdPx)
            {
                closestDistance = distance;
                closestEdge = edge;
            }
        }

        return closestEdge;
    }

    public WallNode? HitTestNode(WallGraph graph, Point worldPos, double thresholdPx)
    {
        WallNode? closestNode = null;
        var closestDistance = double.MaxValue;

        foreach (var node in graph.Nodes)
        {
            var distance = _geometryService.Distance(worldPos, node.Position);

            if (distance < closestDistance && distance <= thresholdPx)
            {
                closestDistance = distance;
                closestNode = node;
            }
        }

        return closestNode;
    }

    public WallNode SubdivideEdge(WallGraph graph, string edgeId, Point position)
    {
        var edge = graph.Edges.FirstOrDefault(e => e.Id == edgeId);
        if (edge.Id == null)
            throw new ArgumentException($"Edge {edgeId} not found", nameof(edgeId));

        var startNode = graph.Nodes.First(n => n.Id == edge.StartNodeId);
        var endNode = graph.Nodes.First(n => n.Id == edge.EndNodeId);

        // Create new node at the subdivision point
        var newNode = new WallNode
        {
            Id = GenerateNodeId(graph),
            Position = position
        };

        // Update the original edge to end at the new node
        var updatedEdge = new WallEdge
        {
            Id = edge.Id,
            StartNodeId = edge.StartNodeId,
            EndNodeId = newNode.Id
        };

        // Create a new edge from the new node to the original end node
        var newEdge = new WallEdge
        {
            Id = GenerateEdgeId(graph),
            StartNodeId = newNode.Id,
            EndNodeId = edge.EndNodeId
        };

        // Apply changes
        graph.Nodes.Add(newNode);
        graph.Edges.Remove(edge);
        graph.Edges.Add(updatedEdge);
        graph.Edges.Add(newEdge);

        return newNode;
    }

    public WallNode AddNodeConnectedTo(WallGraph graph, string targetNodeId, Point position)
    {
        var targetNode = graph.Nodes.FirstOrDefault(n => n.Id == targetNodeId);
        if (targetNode.Id == null)
            throw new ArgumentException($"Node {targetNodeId} not found", nameof(targetNodeId));

        var newNode = new WallNode
        {
            Id = GenerateNodeId(graph),
            Position = position
        };

        var newEdge = new WallEdge
        {
            Id = GenerateEdgeId(graph),
            StartNodeId = targetNodeId,
            EndNodeId = newNode.Id
        };

        graph.Nodes.Add(newNode);
        graph.Edges.Add(newEdge);

        return newNode;
    }

    public void RemoveNode(WallGraph graph, string nodeId)
    {
        var node = graph.Nodes.FirstOrDefault(n => n.Id == nodeId);
        if (node.Id == null)
            return;

        // Get all edges connected to this node
        var connectedEdges = graph.Edges
            .Where(e => e.StartNodeId == nodeId || e.EndNodeId == nodeId)
            .ToList();

        if (connectedEdges.Count == 0)
        {
            // Isolated node, just remove it
            graph.Nodes.Remove(node);
            return;
        }

        if (connectedEdges.Count == 1)
        {
            // Degree 1: just remove the edge and the node
            graph.Edges.Remove(connectedEdges[0]);
            graph.Nodes.Remove(node);
            return;
        }

        if (connectedEdges.Count == 2)
        {
            // Degree 2: remove the node and connect the two neighbors directly
            var edge1 = connectedEdges[0];
            var edge2 = connectedEdges[1];

            var neighbor1 = edge1.StartNodeId == nodeId ? edge1.EndNodeId : edge1.StartNodeId;
            var neighbor2 = edge2.StartNodeId == nodeId ? edge2.EndNodeId : edge2.StartNodeId;

            // Remove both edges and the node
            graph.Edges.Remove(edge1);
            graph.Edges.Remove(edge2);
            graph.Nodes.Remove(node);

            // Create a new edge connecting the neighbors
            var newEdge = new WallEdge
            {
                Id = GenerateEdgeId(graph),
                StartNodeId = neighbor1,
                EndNodeId = neighbor2
            };

            graph.Edges.Add(newEdge);
            return;
        }

        // Degree > 2: just remove the node and all connected edges
        // (This creates disconnected components, which is acceptable for free walls)
        foreach (var edge in connectedEdges)
        {
            graph.Edges.Remove(edge);
        }

        graph.Nodes.Remove(node);
    }

    public int GetNodeDegree(WallGraph graph, string nodeId)
    {
        return graph.Edges.Count(e => e.StartNodeId == nodeId || e.EndNodeId == nodeId);
    }

    public IReadOnlyList<WallEdge> GetEdgesForNode(WallGraph graph, string nodeId)
    {
        return graph.Edges
            .Where(e => e.StartNodeId == nodeId || e.EndNodeId == nodeId)
            .ToList();
    }

    public string GetOtherNodeId(WallEdge edge, string nodeId)
    {
        return edge.StartNodeId == nodeId ? edge.EndNodeId : edge.StartNodeId;
    }

    public Point ClosestPointOnEdge(WallGraph graph, string edgeId, Point worldPos)
    {
        var edge = graph.Edges.FirstOrDefault(e => e.Id == edgeId);
        if (edge.Id == null)
            throw new ArgumentException($"Edge {edgeId} not found", nameof(edgeId));

        var startNode = graph.Nodes.First(n => n.Id == edge.StartNodeId);
        var endNode = graph.Nodes.First(n => n.Id == edge.EndNodeId);

        return _geometryService.ClosestPointOnSegment(worldPos, startNode.Position, endNode.Position);
    }

    public double DistanceToEdge(WallGraph graph, string edgeId, Point worldPos)
    {
        var closest = ClosestPointOnEdge(graph, edgeId, worldPos);
        return _geometryService.Distance(worldPos, closest);
    }

    private static string GenerateNodeId(WallGraph graph)
    {
        // Generate a unique ID using a combination of timestamp and random bytes
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var randomBytes = new byte[4];
        RandomNumberGenerator.Fill(randomBytes);
        var randomPart = Convert.ToHexString(randomBytes).ToLowerInvariant();
        
        var id = $"n_{timestamp}_{randomPart}";
        
        // Ensure uniqueness (extremely unlikely to collide, but just in case)
        while (graph.Nodes.Any(n => n.Id == id))
        {
            RandomNumberGenerator.Fill(randomBytes);
            randomPart = Convert.ToHexString(randomBytes).ToLowerInvariant();
            id = $"n_{timestamp}_{randomPart}";
        }

        return id;
    }

    private static string GenerateEdgeId(WallGraph graph)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var randomBytes = new byte[4];
        RandomNumberGenerator.Fill(randomBytes);
        var randomPart = Convert.ToHexString(randomBytes).ToLowerInvariant();
        
        var id = $"e_{timestamp}_{randomPart}";
        
        while (graph.Edges.Any(e => e.Id == id))
        {
            RandomNumberGenerator.Fill(randomBytes);
            randomPart = Convert.ToHexString(randomBytes).ToLowerInvariant();
            id = $"e_{timestamp}_{randomPart}";
        }

        return id;
    }
}