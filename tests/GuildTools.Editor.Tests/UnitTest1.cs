using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.Editor.Tests;

public class EditorFoundationTests
{
    [Fact]
    public void ToolManager_ActivatesRegisteredTool()
    {
        var tool = new TestTool("select");
        var manager = new ToolManager();
        manager.Register(tool);

        Assert.True(manager.Activate("select"));
        Assert.Same(tool, manager.ActiveTool);
    }

    [Fact]
    public void SelectionService_UsesSingleSelection()
    {
        var selection = new SelectionService();

        selection.SelectRoom("room-1");
        selection.SelectEntity("entity-1");

        Assert.DoesNotContain("room-1", selection.RoomIds);
        Assert.Contains("entity-1", selection.EntityIds);
        Assert.True(selection.HasSelection);

        selection.Clear();
        Assert.False(selection.HasSelection);
    }

    [Fact]
    public void SelectionCommands_DeleteSelectionSupportsUndo()
    {
        var map = new Map();
        var room = new Room { Id = "room-delete", Boundary = new WallGraph() };
        var entity = new Entity { Id = "entity-delete", Position = Point.Empty };
        map.Rooms.Add(room);
        map.Entities.Add(entity);
        var selection = new SelectionService();
        selection.SelectRoom(room.Id);
        selection.AddEntity(entity.Id);
        var history = new CommandHistory();

        history.Execute(SelectionCommands.DeleteSelection(map, selection));

        Assert.Empty(map.Rooms);
        Assert.Empty(map.Entities);
        Assert.True(history.Undo());
        Assert.Contains(room, map.Rooms);
        Assert.Contains(entity, map.Entities);
    }

    [Fact]
    public void SelectionCommands_DuplicateAndMoveSelection()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-source",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) }
                }
            }
        };
        var entity = new Entity { Id = "entity-source", Position = new Point(50, 50), Radius = 10 };
        map.Rooms.Add(room);
        map.Entities.Add(entity);
        var selection = new SelectionService();
        selection.SelectRoom(room.Id);
        selection.AddEntity(entity.Id);
        var history = new CommandHistory();

        history.Execute(new DuplicateSelectionCommand(map, selection, new Point(20, 20)));

        Assert.Equal(2, map.Rooms.Count);
        Assert.Equal(2, map.Entities.Count);

        var duplicateRoom = map.Rooms.Single(item => item.Id != room.Id);
        var duplicateEntity = map.Entities.Single(item => item.Id != entity.Id);
        Assert.Equal(new Point(20, 20), duplicateRoom.Boundary.Nodes[0].Position);
        Assert.Equal(new Point(70, 70), duplicateEntity.Position);

        history.Execute(SelectionCommands.MoveSelection(map, selection, new Point(10, 10)));
        Assert.Equal(new Point(10, 10), room.Boundary.Nodes[0].Position);
        Assert.Equal(new Point(60, 60), entity.Position);
    }

    [Fact]
    public void SelectionCommands_MoveMultipleEntitiesTogether()
    {
        var map = new Map();
        var entityA = new Entity { Id = "a", Position = new Point(10, 10), Radius = 10 };
        var entityB = new Entity { Id = "b", Position = new Point(30, 30), Radius = 10 };
        map.Entities.Add(entityA);
        map.Entities.Add(entityB);
        var selection = new SelectionService();
        selection.AddEntity(entityA.Id);
        selection.AddEntity(entityB.Id);
        var history = new CommandHistory();

        history.Execute(SelectionCommands.MoveSelection(map, selection, new Point(20, 15)));

        Assert.Equal(new Point(30, 25), entityA.Position);
        Assert.Equal(new Point(50, 45), entityB.Position);

        Assert.True(history.Undo());
        Assert.Equal(new Point(10, 10), entityA.Position);
        Assert.Equal(new Point(30, 30), entityB.Position);
    }

    [Fact]
    public void SelectMoveTool_MovesRoomNodeWithUndoAndRedo()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-node",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(100, 0));
        tool.OnPointerMoved(context, new Point(130, 20));
        tool.OnPointerReleased(context, new Point(130, 20));

        Assert.Equal(new Point(130, 20), room.Boundary.Nodes[1].Position);
        Assert.True(context.History.Undo());
        Assert.Equal(new Point(100, 0), room.Boundary.Nodes[1].Position);
        Assert.True(context.History.Redo());
        Assert.Equal(new Point(130, 20), room.Boundary.Nodes[1].Position);
    }

    [Fact]
    public void SelectMoveTool_MarqueeSelectsObjectsInBounds()
    {
        var map = new Map();
        map.Rooms.Add(new Room
        {
            Id = "room-inside",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(10, 10) },
                    new WallNode { Id = "n2", Position = new Point(80, 10) },
                    new WallNode { Id = "n3", Position = new Point(80, 80) },
                    new WallNode { Id = "n4", Position = new Point(10, 80) }
                }
            }
        });
        map.Entities.Add(new Entity { Id = "entity-inside", Position = new Point(40, 40), Radius = 10 });
        map.Entities.Add(new Entity { Id = "entity-outside", Position = new Point(200, 200), Radius = 10 });

        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(0, 0));
        tool.OnPointerMoved(context, new Point(120, 120));
        tool.OnPointerReleased(context, new Point(120, 120));

        Assert.Contains("room-inside", context.Selection.RoomIds);
        Assert.Contains("entity-inside", context.Selection.EntityIds);
        Assert.DoesNotContain("entity-outside", context.Selection.EntityIds);
    }

    [Fact]
    public void SelectionService_SupportsMultipleSelectionSets()
    {
        var selection = new SelectionService();

        selection.SetRooms(["room-1", "room-2"]);
        selection.SetEntities(["entity-1"]);

        Assert.Equal(2, selection.RoomIds.Count);
        Assert.Contains("room-2", selection.RoomIds);
        Assert.Single(selection.EntityIds);
        Assert.False(selection.FreeWallIds.Any());

        selection.Clear();
        Assert.False(selection.HasSelection);
    }

    [Fact]
    public void CommandHistory_UndoAndRedo()
    {
        var history = new CommandHistory();
        var value = 0;
        history.Execute(new TestCommand(
            () => value = 42,
            () => value = 0));

        Assert.Equal(42, value);
        Assert.True(history.Undo());
        Assert.Equal(0, value);
        Assert.True(history.Redo());
        Assert.Equal(42, value);
    }

    [Fact]
    public void SelectMoveTool_MovesRoomAndSupportsUndo()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-1",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(50, 50));
        tool.OnPointerMoved(context, new Point(80, 70));
        tool.OnPointerReleased(context, new Point(80, 70));

        Assert.Contains(room.Id, context.Selection.RoomIds);
        Assert.Equal(new Point(30, 20), room.Boundary.Nodes[0].Position);
        Assert.True(context.History.Undo());
        Assert.Equal(new Point(0, 0), room.Boundary.Nodes[0].Position);
    }

    [Fact]
    public void SelectMoveTool_MovesRoomPreviewSnapsToGrid()
    {
        var map = new Map
        {
            Grid = new GridSettings
            {
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };
        var room = new Room
        {
            Id = "room-snap",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(10, 10) },
                    new WallNode { Id = "n2", Position = new Point(110, 10) },
                    new WallNode { Id = "n3", Position = new Point(110, 110) },
                    new WallNode { Id = "n4", Position = new Point(10, 110) }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(50, 50));
        tool.OnPointerMoved(context, new Point(112, 113));

        Assert.Equal(new Point(90, 90), tool.MovePreviewDelta);

        tool.OnPointerReleased(context, new Point(112, 113));
        Assert.Equal(new Point(100, 100), room.Boundary.Nodes[0].Position);
    }

    [Fact]
    public void SelectMoveTool_MovesEntityAndSupportsRedo()
    {
        var map = new Map();
        var entity = new Entity
        {
            Id = "entity-1",
            Position = new Point(100, 100),
            Radius = 20
        };
        map.Entities.Add(entity);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(100, 100));
        tool.OnPointerMoved(context, new Point(130, 145));
        tool.OnPointerReleased(context, new Point(130, 145));

        Assert.Contains(entity.Id, context.Selection.EntityIds);
        Assert.Equal(new Point(130, 145), entity.Position);
        Assert.True(context.History.Undo());
        Assert.Equal(new Point(100, 100), entity.Position);
        Assert.True(context.History.Redo());
        Assert.Equal(new Point(130, 145), entity.Position);
    }

    [Fact]
    public void DrawRoomTool_CreatesClosedRoomAndSupportsUndo()
    {
        var map = new Map
        {
            Grid = new GridSettings
            {
                SnappingEnabled = false
            }
        };
        var context = new EditorContext(map);
        var tool = new DrawRoomTool();

        tool.OnPointerPressed(context, new Point(10, 20));
        tool.OnPointerReleased(context, new Point(110, 120));

        Assert.Single(map.Rooms);
        Assert.Equal(4, map.Rooms[0].Boundary.Nodes.Count);
        Assert.Equal(4, map.Rooms[0].Boundary.Edges.Count);

        Assert.True(context.History.Undo());
        Assert.Empty(map.Rooms);
    }

    [Fact]
    public void DrawRoomTool_SnapsRectangleToGrid()
    {
        var map = new Map
        {
            Grid = new GridSettings
            {
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };
        var context = new EditorContext(map);
        var tool = new DrawRoomTool();

        tool.OnPointerPressed(context, new Point(12, 18));
        tool.OnPointerReleased(context, new Point(188, 212));

        var room = Assert.Single(map.Rooms);
        Assert.Equal(new Point(0, 0), room.Boundary.Nodes[0].Position);
        Assert.Equal(new Point(200, 200), room.Boundary.Nodes[2].Position);
    }

    [Fact]
    public void EraserTool_RemovesRoomAndUndoRestoresIt()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-eraser",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);

        new EraserTool().OnPointerPressed(context, new Point(50, 50));

        Assert.Empty(map.Rooms);
        Assert.True(context.History.Undo());
        Assert.Contains(room, map.Rooms);
    }

    [Fact]
    public void EraserTool_RemovesEntityAndUndoRestoresIt()
    {
        var map = new Map();
        var entity = new Entity
        {
            Id = "entity-eraser",
            Position = new Point(40, 40),
            Radius = 10
        };
        map.Entities.Add(entity);
        var context = new EditorContext(map);

        new EraserTool().OnPointerPressed(context, new Point(40, 40));

        Assert.Empty(map.Entities);
        Assert.True(context.History.Undo());
        Assert.Contains(entity, map.Entities);
    }

    [Fact]
    public void EraserTool_RemovesFreeWallAndUndoRestoresIt()
    {
        var map = new Map();
        var freeWall = new FreeWall
        {
            Id = "free-wall-eraser",
            Graph = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) }
                },
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" }
                }
            }
        };
        map.FreeWalls.Add(freeWall);
        var context = new EditorContext(map);

        new EraserTool().OnPointerPressed(context, new Point(50, 0));

        Assert.Empty(map.FreeWalls);
        Assert.True(context.History.Undo());
        Assert.Contains(freeWall, map.FreeWalls);
    }

    [Fact]
    public void SelectMoveTool_SubdividesRoomEdge()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-edge",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "e2", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "e3", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "e4", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);

        var tool = new SelectMoveTool();
        tool.OnPointerPressed(context, new Point(50, 0));
        tool.OnPointerMoved(context, new Point(50, 20));
        tool.OnPointerReleased(context, new Point(50, 20));

        Assert.Equal(5, room.Boundary.Nodes.Count);
        Assert.Equal(5, room.Boundary.Edges.Count);
        Assert.True(context.History.Undo());
    }

    [Fact]
    public void SelectMoveTool_SubdividesTheExactClickedEdge()
    {
        var edges = new[]
        {
            (new Point(50, 0), new Point(50, 20), "north"),
            (new Point(100, 50), new Point(120, 50), "east"),
            (new Point(50, 100), new Point(50, 120), "south"),
            (new Point(0, 50), new Point(-20, 50), "west")
        };

        foreach (var (press, drag, expectedEdgeId) in edges)
        {
            var map = new Map();
            var room = new Room
            {
                Id = "room-exact-edge",
                Boundary = new WallGraph
                {
                    Nodes =
                    {
                        new WallNode { Id = "n1", Position = new Point(0, 0) },
                        new WallNode { Id = "n2", Position = new Point(100, 0) },
                        new WallNode { Id = "n3", Position = new Point(100, 100) },
                        new WallNode { Id = "n4", Position = new Point(0, 100) }
                    },
                    Edges =
                    {
                        new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                        new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                        new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                        new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
                    }
                }
            };
            map.Rooms.Add(room);

            var context = new EditorContext(map);
            var tool = new SelectMoveTool();
            tool.OnPointerPressed(context, press);

            Assert.Same(room.Boundary, tool.EdgePreviewGraph);
            Assert.Equal(expectedEdgeId, tool.EdgePreviewEdge?.Id);

            tool.OnPointerMoved(context, drag);
            tool.OnPointerReleased(context, drag);

            Assert.Equal(5, room.Boundary.Nodes.Count);
            Assert.Equal(5, room.Boundary.Edges.Count);
        }
    }

    [Fact]
    public void SelectMoveTool_EdgeDragIsNotProjectedOntoEdge()
    {
        var map = new Map { Grid = new GridSettings { SnappingEnabled = false } };
        var room = new Room
        {
            Id = "room-free-edge",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(50, 0));
        tool.OnPointerMoved(context, new Point(70, -40));

        Assert.Equal(new Point(70, -40), tool.EdgePreviewPosition);

        tool.OnPointerReleased(context, new Point(70, -40));
        Assert.Contains(room.Boundary.Nodes, node => node.Position == new Point(70, -40));
    }

    [Fact]
    public void SelectMoveTool_PreservesEachRoomEdge()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-hit-test",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);

        var points = new[]
        {
            new Point(50, 0),
            new Point(100, 50),
            new Point(50, 100),
            new Point(0, 50)
        };

        foreach (var point in points)
        {
            var testMap = new Map();
            var testRoom = new Room
            {
                Id = "room-hit-test",
                Boundary = new WallGraph
                {
                    Nodes =
                    {
                        new WallNode { Id = "n1", Position = new Point(0, 0) },
                        new WallNode { Id = "n2", Position = new Point(100, 0) },
                        new WallNode { Id = "n3", Position = new Point(100, 100) },
                        new WallNode { Id = "n4", Position = new Point(0, 100) }
                    },
                    Edges =
                    {
                        new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                        new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                        new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                        new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
                    }
                }
            };
            testMap.Rooms.Add(testRoom);

            var context = new EditorContext(testMap);
            var tool = new SelectMoveTool();
            tool.OnPointerPressed(context, point);
            tool.OnPointerMoved(context, point + new Point(5, 5));
            tool.OnPointerReleased(context, point + new Point(5, 5));

            Assert.Equal(5, testRoom.Boundary.Nodes.Count);
            Assert.Equal(5, testRoom.Boundary.Edges.Count);
            Assert.True(context.History.Undo());
            Assert.Equal(4, testRoom.Boundary.Nodes.Count);
        }
    }

    [Fact]
    public void WallGraphService_HitTestReturnsOnlyClickedEdge()
    {
        var graph = new WallGraph
        {
            Nodes =
            {
                new WallNode { Id = "n1", Position = new Point(0, 0) },
                new WallNode { Id = "n2", Position = new Point(100, 0) },
                new WallNode { Id = "n3", Position = new Point(100, 100) },
                new WallNode { Id = "n4", Position = new Point(0, 100) }
            },
            Edges =
            {
                new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
            }
        };
        var service = new WallGraphService();

        Assert.Equal("north", service.HitTestEdge(graph, new Point(50, 0), 12)?.Id);
        Assert.Equal("east", service.HitTestEdge(graph, new Point(100, 50), 12)?.Id);
        Assert.Equal("south", service.HitTestEdge(graph, new Point(50, 100), 12)?.Id);
        Assert.Equal("west", service.HitTestEdge(graph, new Point(0, 50), 12)?.Id);
        Assert.Null(service.HitTestEdge(graph, new Point(50, 50), 12));
    }

    [Fact]
    public void SelectMoveTool_ClickDoesNotSubdivideEdge()
    {
        var map = new Map();
        var room = new Room
        {
            Id = "room-click-edge",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "e2", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "e3", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "e4", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);
        var tool = new SelectMoveTool();

        tool.OnPointerPressed(context, new Point(50, 0));
        tool.OnPointerReleased(context, new Point(50, 0));

        Assert.Equal(4, room.Boundary.Nodes.Count);
        Assert.Equal(4, room.Boundary.Edges.Count);
    }

    [Fact]
    public void SubdivideEdgeCommand_SplitsEdgeAndUndoRestoresGraph()
    {
        var graph = new WallGraph
        {
            Nodes =
            {
                new WallNode { Id = "n1", Position = new Point(0, 0) },
                new WallNode { Id = "n2", Position = new Point(100, 0) }
            },
            Edges =
            {
                new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" }
            }
        };
        var history = new CommandHistory();
        history.Execute(new SubdivideEdgeCommand(graph, "e1", new Point(50, 0)));

        Assert.Equal(3, graph.Nodes.Count);
        Assert.Equal(2, graph.Edges.Count);

        Assert.True(history.Undo());
        Assert.Equal(2, graph.Nodes.Count);
        Assert.Single(graph.Edges);

        Assert.True(history.Redo());
        Assert.Equal(3, graph.Nodes.Count);
        Assert.Equal(2, graph.Edges.Count);
    }

    [Fact]
    public void SubdivideNorthEdge_WithOutsidePoint_PreservesEdgeTopology()
    {
        var map = new Map { Grid = new GridSettings { SnappingEnabled = false } };
        var room = new Room
        {
            Id = "room-north",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(0, 0) },
                    new WallNode { Id = "n2", Position = new Point(100, 0) },
                    new WallNode { Id = "n3", Position = new Point(100, 100) },
                    new WallNode { Id = "n4", Position = new Point(0, 100) }
                },
                Edges =
                {
                    new WallEdge { Id = "north", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "east", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "south", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "west", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        };
        map.Rooms.Add(room);
        var context = new EditorContext(map);

        context.History.Execute(new SubdivideEdgeCommand(room.Boundary, "north", new Point(70, -40)));

        var newNode = Assert.Single(room.Boundary.Nodes, node => node.Position == new Point(70, -40));
        Assert.Contains(room.Boundary.Edges, edge => edge.StartNodeId == "n1" && edge.EndNodeId == newNode.Id);
        Assert.Contains(room.Boundary.Edges, edge => edge.StartNodeId == newNode.Id && edge.EndNodeId == "n2");
        Assert.Contains(room.Boundary.Edges, edge => edge.StartNodeId == "n2" && edge.EndNodeId == "n3");
        Assert.Contains(room.Boundary.Edges, edge => edge.StartNodeId == "n3" && edge.EndNodeId == "n4");
        Assert.Contains(room.Boundary.Edges, edge => edge.StartNodeId == "n4" && edge.EndNodeId == "n1");

        Assert.True(context.History.Undo());
        Assert.Equal(4, room.Boundary.Nodes.Count);
        Assert.Equal(4, room.Boundary.Edges.Count);
    }

    [Fact]
    public void FreeWallTool_FinishesPolylineAndSupportsUndo()
    {
        var map = new Map
        {
            Grid = new GridSettings { SnappingEnabled = false }
        };
        var context = new EditorContext(map);
        var tool = new FreeWallTool();

        tool.OnPointerPressed(context, new Point(10, 10));
        tool.OnPointerPressed(context, new Point(100, 10));
        tool.OnPointerPressed(context, new Point(100, 100));
        tool.Finish(context);

        var freeWall = Assert.Single(map.FreeWalls);
        Assert.Equal(3, freeWall.Graph.Nodes.Count);
        Assert.Equal(2, freeWall.Graph.Edges.Count);

        Assert.True(context.History.Undo());
        Assert.Empty(map.FreeWalls);
    }

    [Fact]
    public void FreeWallTool_FreehandTrailCreatesWallOnRelease()
    {
        var map = new Map
        {
            Grid = new GridSettings { SnappingEnabled = false }
        };
        var context = new EditorContext(map);
        var tool = new FreeWallTool();
        tool.SetFreehandMode(true);

        tool.OnPointerPressed(context, new Point(0, 0));
        tool.OnPointerMoved(context, new Point(20, 5));
        tool.OnPointerMoved(context, new Point(40, 15));
        tool.OnPointerMoved(context, new Point(60, 25));
        tool.OnPointerReleased(context, new Point(60, 25));

        Assert.Single(map.FreeWalls);
        Assert.True(map.FreeWalls[0].Graph.Nodes.Count >= 3);
        Assert.Empty(tool.PreviewPoints);

        tool.OnPointerReleased(context, new Point(60, 25));
        Assert.Single(map.FreeWalls);
    }

    [Fact]
    public void FreeWallTool_SnapsSegmentPoints()
    {
        var map = new Map
        {
            Grid = new GridSettings
            {
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };
        var context = new EditorContext(map);
        var tool = new FreeWallTool();

        tool.OnPointerPressed(context, new Point(12, 18));
        tool.OnPointerPressed(context, new Point(188, 212));

        Assert.Equal(new Point(0, 0), tool.PreviewPoints[0]);
        Assert.Equal(new Point(200, 200), tool.PreviewPoints[1]);
    }

    [Fact]
    public void EditorSession_MarksDirtyAndSaved()
    {
        var session = new EditorSession(new Map());

        session.MarkDirty();
        Assert.True(session.IsDirty);

        session.MarkSaved();
        Assert.False(session.IsDirty);
    }

    private sealed class TestTool(string id) : ITool
    {
        public string Id { get; } = id;

        public void OnPointerPressed(EditorContext context, Point position) { }
        public void OnPointerMoved(EditorContext context, Point position) { }
        public void OnPointerReleased(EditorContext context, Point position) { }
    }

    private sealed class TestCommand(Action execute, Action undo) : IEditorCommand
    {
        public void Execute() => execute();
        public void Undo() => undo();
    }
}
