using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class EditorContext
{
    public EditorContext(Map map)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
    }

    public Map Map { get; }
    public SelectionService Selection { get; } = new();
    public CommandHistory History { get; } = new();
}
