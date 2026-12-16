using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class MoveNodeCommand : IEditorCommand
{
    private readonly WallNode _node;
    private readonly Point _startPosition;
    private Point _position;

    public MoveNodeCommand(WallNode node, Point position)
    {
        _node = node ?? throw new ArgumentNullException(nameof(node));
        _startPosition = node.Position;
        _position = position;
    }

    public void MoveTo(Point position)
    {
        _position = position;
        _node.Position = position;
    }

    public void Execute()
    {
        _node.Position = _position;
    }

    public void Undo()
    {
        _node.Position = _startPosition;
    }
}
