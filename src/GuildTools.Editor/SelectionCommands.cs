using GuildTools.Core.Models;

namespace GuildTools.Editor;

public static class SelectionCommands
{
    public static IEditorCommand DeleteSelection(Map map, SelectionService selection)
    {
        var commands = new List<IEditorCommand>();

        foreach (var roomId in selection.RoomIds.ToArray())
        {
            var room = map.Rooms.FirstOrDefault(item => item.Id == roomId);
            if (room != null)
                commands.Add(new RemoveRoomCommand(map, room));
        }

        foreach (var freeWallId in selection.FreeWallIds.ToArray())
        {
            var freeWall = map.FreeWalls.FirstOrDefault(item => item.Id == freeWallId);
            if (freeWall != null)
                commands.Add(new RemoveFreeWallCommand(map, freeWall));
        }

        foreach (var entityId in selection.EntityIds.ToArray())
        {
            var entity = map.Entities.FirstOrDefault(item => item.Id == entityId);
            if (entity != null)
                commands.Add(new RemoveEntityCommand(map, entity));
        }

        return new CompositeCommand(commands);
    }

    public static IEditorCommand MoveSelection(Map map, SelectionService selection, Point delta)
    {
        var rooms = selection.RoomIds
            .Select(id => map.Rooms.FirstOrDefault(room => room.Id == id))
            .Where(room => room != null)
            .Cast<Room>();

        var entities = selection.EntityIds
            .Select(id => map.Entities.FirstOrDefault(entity => entity.Id == id))
            .Where(entity => entity != null)
            .Cast<Entity>();

        return new MoveSelectionCommand(rooms, entities, delta);
    }
}
