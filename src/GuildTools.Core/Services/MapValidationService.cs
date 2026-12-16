using System.Collections.Generic;
using System.Linq;
using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Validates map data integrity and structure.
/// </summary>
public sealed class MapValidationService : IMapValidationService
{
    private readonly IGeometryService _geometryService;

    public MapValidationService() : this(new GeometryService())
    {
    }

    public MapValidationService(IGeometryService geometryService)
    {
        _geometryService = geometryService;
    }

    public IReadOnlyList<ValidationResult> Validate(Map map)
    {
        var results = new List<ValidationResult>();

        if (map == null)
        {
            results.Add(ValidationResult.Error("Map is null"));
            return results;
        }

        // Validate basic fields
        if (string.IsNullOrWhiteSpace(map.Id))
            results.Add(ValidationResult.Error("Map ID is empty"));

        if (map.Grid == null)
            results.Add(ValidationResult.Error("Map grid settings are null"));

        if (map.Camera == null)
            results.Add(ValidationResult.Error("Map camera state is null"));

        // Validate layers
        if (map.Layers == null)
        {
            results.Add(ValidationResult.Error("Map layers are null"));
        }
        else
        {
            var requiredLayers = new[] { LayerType.Background, LayerType.Rooms, LayerType.FreeWalls, LayerType.Entities, LayerType.Overlays };
            var presentTypes = map.Layers.Select(l => l.Type).ToHashSet();

            foreach (var required in requiredLayers)
            {
                if (!presentTypes.Contains(required))
                    results.Add(ValidationResult.Warning($"Missing layer type: {required}"));
            }
        }

        // Validate rooms
        if (map.Rooms != null)
        {
            for (var i = 0; i < map.Rooms.Count; i++)
            {
                var roomResults = ValidateRoomBoundary(map.Rooms[i]);
                foreach (var result in roomResults)
                {
                    results.Add(new ValidationResult(
                        result.IsError,
                        result.Message,
                        $"Room[{i}]: {result.Context}"
                    ));
                }
            }
        }

        // Validate free walls
        if (map.FreeWalls != null)
        {
            for (var i = 0; i < map.FreeWalls.Count; i++)
            {
                var wallResults = ValidateWallGraph(map.FreeWalls[i].Graph, $"FreeWall[{i}]");
                results.AddRange(wallResults);
            }
        }

        // Validate entities
        if (map.Entities != null)
        {
            for (var i = 0; i < map.Entities.Count; i++)
            {
                var entity = map.Entities[i];
                if (string.IsNullOrWhiteSpace(entity.Id))
                    results.Add(ValidationResult.Error($"Entity[{i}] has empty ID"));
                if (entity.Radius <= 0)
                    results.Add(ValidationResult.Warning($"Entity[{i}] has invalid radius: {entity.Radius}"));
            }
        }

        return results;
    }

    public IReadOnlyList<ValidationResult> ValidateWallGraph(WallGraph graph, string context)
    {
        var results = new List<ValidationResult>();

        if (graph == null)
        {
            results.Add(ValidationResult.Error($"{context}: WallGraph is null"));
            return results;
        }

        // Validate nodes
        if (graph.Nodes == null || graph.Nodes.Count < 2)
        {
            results.Add(ValidationResult.Error($"{context}: WallGraph must have at least 2 nodes"));
            return results;
        }

        // Check for duplicate node IDs
        var nodeIds = graph.Nodes.Select(n => n.Id).ToList();
        var duplicateNodeIds = nodeIds.GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        foreach (var dupId in duplicateNodeIds)
        {
            results.Add(ValidationResult.Warning($"{context}: Duplicate node ID: {dupId}"));
        }

        // Validate edges
        if (graph.Edges == null || graph.Edges.Count == 0)
        {
            results.Add(ValidationResult.Error($"{context}: WallGraph must have at least 1 edge"));
            return results;
        }

        // Check for duplicate edge IDs
        var edgeIds = graph.Edges.Select(e => e.Id).ToList();
        var duplicateEdgeIds = edgeIds.GroupBy(id => id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        foreach (var dupId in duplicateEdgeIds)
        {
            results.Add(ValidationResult.Warning($"{context}: Duplicate edge ID: {dupId}"));
        }

        // Validate edge references
        foreach (var edge in graph.Edges)
        {
            if (string.IsNullOrWhiteSpace(edge.StartNodeId))
            {
                results.Add(ValidationResult.Error($"{context}: Edge {edge.Id} has empty StartNodeId"));
            }
            else if (!nodeIds.Contains(edge.StartNodeId))
            {
                results.Add(ValidationResult.Error($"{context}: Edge {edge.Id} references non-existent node: {edge.StartNodeId}"));
            }

            if (string.IsNullOrWhiteSpace(edge.EndNodeId))
            {
                results.Add(ValidationResult.Error($"{context}: Edge {edge.Id} has empty EndNodeId"));
            }
            else if (!nodeIds.Contains(edge.EndNodeId))
            {
                results.Add(ValidationResult.Error($"{context}: Edge {edge.Id} references non-existent node: {edge.EndNodeId}"));
            }
        }

        // Check for NaN/Infinity coordinates
        foreach (var node in graph.Nodes)
        {
            if (double.IsNaN(node.Position.X) || double.IsInfinity(node.Position.X))
                results.Add(ValidationResult.Error($"{context}: Node {node.Id} has invalid X coordinate: {node.Position.X}"));
            if (double.IsNaN(node.Position.Y) || double.IsInfinity(node.Position.Y))
                results.Add(ValidationResult.Error($"{context}: Node {node.Id} has invalid Y coordinate: {node.Position.Y}"));
        }

        return results;
    }

    public IReadOnlyList<ValidationResult> ValidateRoomBoundary(Room room)
    {
        var results = new List<ValidationResult>();

        if (room == null)
        {
            results.Add(ValidationResult.Error("Room is null"));
            return results;
        }

        if (string.IsNullOrWhiteSpace(room.Id))
            results.Add(ValidationResult.Error($"Room has empty ID"));

        // Validate the boundary graph
        var graphResults = ValidateWallGraph(room.Boundary, $"Room '{room.Name}'");
        results.AddRange(graphResults);

        if (room.Boundary?.Nodes != null && room.Boundary.Nodes.Count >= 3)
        {
            // Check if the boundary forms a single closed cycle
            var nodeIds = room.Boundary.Nodes.Select(n => n.Id).ToHashSet();
            var edgeCount = room.Boundary.Edges?.Count ?? 0;

            if (edgeCount != room.Boundary.Nodes.Count)
            {
                results.Add(ValidationResult.Error(
                    $"Room '{room.Name}' boundary must form a single closed cycle: expected {room.Boundary.Nodes.Count} edges, found {edgeCount}",
                    "Boundary"
                ));
            }

            // Verify each node has degree 2 (closed cycle)
            foreach (var nodeId in nodeIds)
            {
                var degree = room.Boundary.Edges.Count(e => e.StartNodeId == nodeId || e.EndNodeId == nodeId);
                if (degree != 2)
                {
                    results.Add(ValidationResult.Error(
                        $"Room '{room.Name}' boundary is not a closed cycle: node {nodeId} has degree {degree} (expected 2)",
                        "Boundary"
                    ));
                }
            }
        }

        return results;
    }
}