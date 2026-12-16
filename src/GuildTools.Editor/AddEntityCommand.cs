using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class AddEntityCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly Entity _entity;

    public AddEntityCommand(Map map, Entity entity)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _entity = entity ?? throw new ArgumentNullException(nameof(entity));
    }

    public void Execute()
    {
        if (!_map.Entities.Contains(_entity))
            _map.Entities.Add(_entity);
    }

    public void Undo() => _map.Entities.Remove(_entity);
}
