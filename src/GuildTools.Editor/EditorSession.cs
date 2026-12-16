using GuildTools.Core.Models;

namespace GuildTools.Editor;

public sealed class EditorSession
{
    public EditorSession(Map map)
    {
        Context = new EditorContext(map);
    }

    public EditorContext Context { get; }
    public ToolManager Tools { get; } = new();
    public bool IsDirty { get; private set; }

    public void MarkDirty()
    {
        IsDirty = true;
        Context.Map.ModifiedAt = DateTime.UtcNow;
    }

    public void MarkSaved()
    {
        IsDirty = false;
    }
}
