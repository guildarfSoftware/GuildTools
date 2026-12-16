using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class MoveRoomCommand : IEditorCommand
{
    private readonly Room _room;
    private readonly Point _delta;

    public MoveRoomCommand(Room room, Point delta)
    {
        _room = room ?? throw new ArgumentNullException(nameof(room));
        _delta = delta;
    }

    public void Execute() => Move(_delta);
    public void Undo() => Move(new Point(-_delta.X, -_delta.Y));

    private void Move(Point delta)
    {
        foreach (var node in _room.Boundary.Nodes)
            node.Position = node.Position + delta;
    }
}
