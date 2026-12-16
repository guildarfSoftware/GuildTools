using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class SelectionService
{
    private readonly HashSet<string> _roomIds = new(StringComparer.Ordinal);
    private readonly HashSet<string> _freeWallIds = new(StringComparer.Ordinal);
    private readonly HashSet<string> _entityIds = new(StringComparer.Ordinal);

    public IReadOnlyCollection<string> RoomIds => _roomIds;
    public IReadOnlyCollection<string> FreeWallIds => _freeWallIds;
    public IReadOnlyCollection<string> EntityIds => _entityIds;
    public bool HasSelection => _roomIds.Count > 0 || _freeWallIds.Count > 0 || _entityIds.Count > 0;

    public void SelectRoom(string id)
    {
        Clear();
        _roomIds.Add(id);
    }

    public void SelectFreeWall(string id)
    {
        Clear();
        _freeWallIds.Add(id);
    }

    public void SelectEntity(string id)
    {
        Clear();
        _entityIds.Add(id);
    }

    public void Clear()
    {
        _roomIds.Clear();
        _freeWallIds.Clear();
        _entityIds.Clear();
    }
}
