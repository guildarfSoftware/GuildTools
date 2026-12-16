using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class AddFreeWallCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly FreeWall _freeWall;

    public AddFreeWallCommand(Map map, FreeWall freeWall)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _freeWall = freeWall ?? throw new ArgumentNullException(nameof(freeWall));
    }

    public void Execute()
    {
        if (!_map.FreeWalls.Contains(_freeWall))
            _map.FreeWalls.Add(_freeWall);
    }

    public void Undo() => _map.FreeWalls.Remove(_freeWall);
}
