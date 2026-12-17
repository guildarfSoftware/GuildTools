# 006 — Current Project State

> Verification snapshot dated 2026-12-16. Update this document after each completed phase or major milestone.

## Summary

GuildTools is currently a working .NET/Avalonia shell with a substantial domain Core implementation and a first SkiaSharp map canvas. It is not yet a complete map editor: visual map editing tools and full editor workflows remain pending.

The last verified state is:

- The `GuildTools.App` project builds and starts.
- The Avalonia main window opens.
- Spanish/English language selection works.
- A SkiaSharp-backed demo map canvas opens and shows a grid plus a sample room.
- Left-drag pans and mouse wheel zooms the demo viewport.
- Core projects and test projects compile individually.
- Core tests, Editor tests, and Rendering tests pass.
- The complete solution build currently has an MSBuild/VS Code C# DevKit environment issue, while individual projects build successfully.

## Implemented

### Foundation

- Git repository and `.gitignore` exist.
- `GuildTools.sln` contains Core, Rendering, Editor, and App projects.
- Projects target `net9.0`.
- Avalonia 11, CommunityToolkit.Mvvm, and Microsoft.Extensions.DependencyInjection are referenced.
- Avalonia main window and MVVM shell are connected.
- Basic English/Spanish localization service and selector exist.
- Test projects exist for Core, Editor, and Rendering.

### Core domain

- `Map`, `Room`, `FreeWall`, `Entity`, `WallGraph`, `WallNode`, `WallEdge`, `Layer`, `GridSettings`, and `CameraState` models exist.
- `Point`, `Rect`, and RGBA `Color` support exist.
- Map JSON serialization/deserialization with format and version validation exists.
- Map save/load file operations exist and validate maps before persistence.
- Map validation service exists.
- Geometry service exists for distances, intersections, polygons, bounds, normalization, and hit-testing helpers.
- Snapping service exists.
- Wall graph service exists for edge/node hit-testing, subdivision, node connection, node removal, and edge repair.
- Minimal `IModuleContract` and `IEventBus` contracts exist.

### Application

- Avalonia desktop lifecycle starts correctly.
- `MainViewModel` is registered with Dependency Injection.
- The window title and greeting are localized.
- New/Open/Save/Save As actions use native file dialogs and `MapFileService`.
- Persistence shortcuts support Ctrl+N, Ctrl+O, Ctrl+S, and Ctrl+Shift+S.
- Status bar and unsaved-close confirmation are implemented.
- Right-side fixed-layer visibility/lock panel and basic properties panel are present.
- Room and entity movement show snapped previews until release; edge subdivision keeps the exact clicked edge and shows both split segments until release.
- The language selector updates the current culture.

## Not implemented

### Rendering

- Free-wall and entity renderers.
- Per-type renderer separation for rooms, walls, entities, and overlays.
- Object culling.
- PNG export.
- Rendering tests beyond the placeholder project.

### Editor

- `ITool`, `ToolManager`, `EditorContext`, `EditorSession`, `SelectionService`, and `CommandHistory` foundation.
- `SelectMoveTool` for room/entity selection and release-move.
- `MoveRoomCommand`, `MoveEntityCommand`, `MoveNodeCommand`, `AddRoomCommand`, `RemoveRoomCommand`, `RemoveEntityCommand`, and `SubdivideEdgeCommand` with undo/redo.
- `DrawRoomTool` creates snapped or free rectangular rooms.
- `EraserTool` removes rooms, free walls, and entities with undo.
- `FreeWallTool` supports snapped segment polylines and freehand trails, both with undo.
- Avalonia canvas integrates Select, Room, Free Wall, and Eraser tools with `V`, `R`, `P`, `E`, `Enter`, `Ctrl+Z`, and `Ctrl+Y` shortcuts.
- Multi-selection, marquee hit-testing, compound snapped movement, Delete, Ctrl+A, Ctrl+D, and move/delete/duplicate commands are available.
- Room/entity canvas integration remains partially complete; live drag preview is pending.
- Wall/node hit-testing and virtual edge handles remain pending.
- Room drawing tool.
- Free-wall tool.
- Eraser.
- Marquee selection.
- Undo/redo command history.
- Entity placement/movement.
- Visual node handles and edge subdivision UX.
- Functional grid snapping in UI tools.
- Layer visibility controls.

### UI

- Toolbar and properties panel.
- Full map editor layout and layers panel.
- Save/open/export menus.
- Status bar.
- Unsaved-change confirmation.
- Persistent app settings.
- Complete UI localization of the map editor.

### Persistence/UI integration

- No UI action is yet wired to new/open/save/export operations.
- PNG export remains a `NotImplementedException` in `MapFileService`.
- JSON round-trip behavior exists, but broader integration tests are incomplete.

## Known verification issues

- Individual project builds pass.
- `GuildTools.Core.Tests`, `GuildTools.Editor.Tests`, and `GuildTools.Rendering.Tests` pass as separate projects.
- Building the whole solution from VS Code currently reports a C# DevKit/MSBuild `System.Runtime, Version=10.0.0.0` load issue.
- Core builds with nullable-reference warnings in geometry/wall graph validation code.
- Editor and Rendering test projects contain placeholder tests.

## Recommended next task

Continue Phase 2 before editor tools:

1. Add free-wall and entity renderers.
2. Improve grid rendering and zoom thresholds.
3. Add culling for large maps.
4. Add PNG export using the verified renderer.
5. Add focused integration and golden rendering tests.

Do not begin editor tools or UI panels until the map can be rendered and the camera transforms are independently verified.

## Verification commands

```powershell
dotnet build src/GuildTools.Core/GuildTools.Core.csproj
dotnet build src/GuildTools.Rendering/GuildTools.Rendering.csproj
dotnet build src/GuildTools.Editor/GuildTools.Editor.csproj
dotnet build src/GuildTools.App/GuildTools.App.csproj

dotnet test tests/GuildTools.Core.Tests/GuildTools.Core.Tests.csproj --no-restore
dotnet test tests/GuildTools.Editor.Tests/GuildTools.Editor.Tests.csproj --no-restore
dotnet test tests/GuildTools.Rendering.Tests/GuildTools.Rendering.Tests.csproj --no-restore

dotnet run --project src/GuildTools.App/GuildTools.App.csproj
```
