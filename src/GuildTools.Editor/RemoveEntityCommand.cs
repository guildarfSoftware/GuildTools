using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class RemoveEntityCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly Entity _entity;
    private readonly int _index;

    public RemoveEntityCommand(Map map, Entity entity)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _entity = entity ?? throw new ArgumentNullException(nameof(entity));
        _index = _map.Entities.IndexOf(entity);
    }

    public void Execute()
    {
        _map.Entities.Remove(_entity);
    }

    public void Undo()
    {
        if (_index >= 0 && _index <= _map.Entities.Count)
            _map.Entities.Insert(_index, _entity);
    }
}
