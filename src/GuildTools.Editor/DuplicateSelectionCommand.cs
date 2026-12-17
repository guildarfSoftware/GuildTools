using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class DuplicateSelectionCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly IReadOnlyList<Room> _rooms;
    private readonly IReadOnlyList<Entity> _entities;

    public DuplicateSelectionCommand(Map map, SelectionService selection, Point offset)
    {
        _map = map;
        _rooms = CreateRooms(selection, map, offset);
        _entities = CreateEntities(selection, map, offset);
    }

    public void Execute()
    {
        foreach (var room in _rooms)
        {
            if (!_map.Rooms.Contains(room))
                _map.Rooms.Add(room);
        }

        foreach (var entity in _entities)
        {
            if (!_map.Entities.Contains(entity))
                _map.Entities.Add(entity);
        }
    }

    public void Undo()
    {
        foreach (var room in _rooms)
            _map.Rooms.Remove(room);

        foreach (var entity in _entities)
            _map.Entities.Remove(entity);
    }

    private static IReadOnlyList<Room> CreateRooms(SelectionService selection, Map map, Point offset)
    {
        var result = new List<Room>();

        foreach (var roomId in selection.RoomIds)
        {
            var source = map.Rooms.FirstOrDefault(room => room.Id == roomId);
            if (source == null)
                continue;

            var nodes = source.Boundary.Nodes
                .Select(node => new WallNode
                {
                    Id = Guid.NewGuid().ToString(),
                    Position = node.Position + offset
                })
                .ToArray();

            var nodeIds = source.Boundary.Nodes
                .Zip(nodes, (sourceNode, copyNode) => new { SourceId = sourceNode.Id, CopyId = copyNode.Id })
                .ToDictionary(pair => pair.SourceId, pair => pair.CopyId);

            var edges = source.Boundary.Edges
                .Select(edge => new WallEdge
                {
                    Id = Guid.NewGuid().ToString(),
                    StartNodeId = nodeIds[edge.StartNodeId],
                    EndNodeId = nodeIds[edge.EndNodeId]
                })
                .ToList();

            result.Add(new Room
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"{source.Name} Copy",
                Boundary = new WallGraph
                {
                    Nodes = nodes.ToList(),
                    Edges = edges
                },
                FillColor = source.FillColor,
                WallColor = source.WallColor,
                WallThickness = source.WallThickness
            });
        }

        return result;
    }

    private static IReadOnlyList<Entity> CreateEntities(SelectionService selection, Map map, Point offset)
    {
        var result = new List<Entity>();

        foreach (var entityId in selection.EntityIds)
        {
            var source = map.Entities.FirstOrDefault(entity => entity.Id == entityId);
            if (source == null)
                continue;

            result.Add(new Entity
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"{source.Name} Copy",
                Position = source.Position + offset,
                Radius = source.Radius,
                FillColor = source.FillColor
            });
        }

        return result;
    }
}
