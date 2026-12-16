namespace GuildTools.Editor;

public sealed class CommandHistory
{
    private readonly Stack<IEditorCommand> _undo = new();
    private readonly Stack<IEditorCommand> _redo = new();

    public bool CanUndo => _undo.Count > 0;
    public bool CanRedo => _redo.Count > 0;

    public void Execute(IEditorCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public bool Undo()
    {
        if (!CanUndo)
            return false;

        var command = _undo.Pop();
        command.Undo();
        _redo.Push(command);
        return true;
    }

    public bool Redo()
    {
        if (!CanRedo)
            return false;

        var command = _redo.Pop();
        command.Execute();
        _undo.Push(command);
        return true;
    }
}
