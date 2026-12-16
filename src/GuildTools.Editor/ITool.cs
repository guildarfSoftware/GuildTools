using GuildTools.Core.Models;

namespace GuildTools.Editor;

public interface ITool
{
    string Id { get; }
    void OnPointerPressed(EditorContext context, Point position);
    void OnPointerMoved(EditorContext context, Point position);
    void OnPointerReleased(EditorContext context, Point position);
}
