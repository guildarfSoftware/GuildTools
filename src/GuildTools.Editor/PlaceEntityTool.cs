using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor;

public sealed class PlaceEntityTool : ITool
{
    private readonly ISnappingService _snapping;

    public PlaceEntityTool() : this(new SnappingService()) { }

    public PlaceEntityTool(ISnappingService snapping)
    {
        _snapping = snapping;
    }

    public string Id => "entity";

    public void OnPointerPressed(EditorContext context, Point position)
    {
        var snapped = _snapping.Snap(position, context.Map.Grid);
        var entity = new Entity
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Token",
            Position = snapped,
            Radius = 16,
            FillColor = new Color(70, 180, 120, 255)
        };

        context.History.Execute(new AddEntityCommand(context.Map, entity));
    }

    public void OnPointerMoved(EditorContext context, Point position) { }
    public void OnPointerReleased(EditorContext context, Point position) { }
}
