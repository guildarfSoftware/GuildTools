namespace GuildTools.Editor;

public interface IEditorCommand
{
    void Execute();
    void Undo();
}
