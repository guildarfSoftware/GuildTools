using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class RemoveFreeWallCommand : IEditorCommand
{
    private readonly Map _map;
    private readonly FreeWall _freeWall;
    private readonly int _index;

    public RemoveFreeWallCommand(Map map, FreeWall freeWall)
    {
        _map = map ?? throw new ArgumentNullException(nameof(map));
        _freeWall = freeWall ?? throw new ArgumentNullException(nameof(freeWall));
        _index = _map.FreeWalls.IndexOf(freeWall);
    }

    public void Execute()
    {
        _map.FreeWalls.Remove(_freeWall);
    }

    public void Undo()
    {
        if (_index >= 0 && _index <= _map.FreeWalls.Count)
            _map.FreeWalls.Insert(_index, _freeWall);
    }
}
