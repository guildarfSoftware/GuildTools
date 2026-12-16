using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class RemoveRoomCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly Room _room;
    private readonly int _index;

    public RemoveRoomCommand(Map map, Room room)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _room = room ?? throw new ArgumentNullException(nameof(room));
        _index = _map.Rooms.IndexOf(room);
    }

    public void Execute()
    {
        _map.Rooms.Remove(_room);
    }

    public void Undo()
    {
        if (_index >= 0 && _index <= _map.Rooms.Count)
            _map.Rooms.Insert(_index, _room);
    }
}
