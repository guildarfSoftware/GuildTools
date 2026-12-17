using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class MoveSelectionCommand : IEditorCommand
{
    private readonly IReadOnlyList<Room> _rooms;
    private readonly IReadOnlyList<Entity> _entities;
    private readonly Point _delta;

    public MoveSelectionCommand(IEnumerable<Room> rooms, IEnumerable<Entity> entities, Point delta)
    {
        _rooms = rooms.ToArray();
        _entities = entities.ToArray();
        _delta = delta;
    }

    public void Execute() => Move(_delta);
    public void Undo() => Move(new Point(-_delta.X, -_delta.Y));

    private void Move(Point delta)
    {
        foreach (var room in _rooms)
        {
            foreach (var node in room.Boundary.Nodes)
                node.Position += delta;
        }

        foreach (var entity in _entities)
            entity.Position += delta;
    }
}
