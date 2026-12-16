using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class MoveEntityCommand : IEditorCommand
{
    private readonly Entity _entity;
    private readonly Point _delta;

    public MoveEntityCommand(Entity entity, Point delta)
    {
        _entity = entity ?? throw new ArgumentNullException(nameof(entity));
        _delta = delta;
    }

    public void Execute() => _entity.Position += _delta;
    public void Undo() => _entity.Position -= _delta;
}
