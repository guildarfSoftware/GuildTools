using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class AddRoomCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly Room _room;

    public AddRoomCommand(Map map, Room room)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _room = room ?? throw new ArgumentNullException(nameof(room));
    }

    public void Execute()
    {
        if (!_map.Rooms.Contains(_room))
            _map.Rooms.Add(_room);
    }

    public void Undo() => _map.Rooms.Remove(_room);
}
