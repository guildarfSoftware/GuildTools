namespace GuildTools.Editor;

public sealed class ToolManager
{
    private readonly Dictionary<string, ITool> _tools = new(StringComparer.Ordinal);

    public ITool? ActiveTool { get; private set; }

    public void Register(ITool tool)
    {
        ArgumentNullException.ThrowIfNull(tool);
        _tools[tool.Id] = tool;
    }

    public bool Activate(string toolId)
    {
        if (!_tools.TryGetValue(toolId, out var tool))
            return false;

        ActiveTool = tool;
        return true;
    }
}
