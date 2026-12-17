namespace GuildTools.Editor;

public sealed class CompositeCommand : IEditorCommand
{
    private readonly IReadOnlyList<IEditorCommand> _commands;

    public CompositeCommand(IEnumerable<IEditorCommand> commands)
    {
        _commands = commands.ToArray();
    }

    public void Execute()
    {
        foreach (var command in _commands)
            command.Execute();
    }

    public void Undo()
    {
        for (var i = _commands.Count - 1; i >= 0; i--)
            _commands[i].Undo();
    }
}
