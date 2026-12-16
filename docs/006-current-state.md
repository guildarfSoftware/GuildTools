# 006 — Current Project State

> Verification snapshot dated 2026-12-16. Update this document after each completed phase or major milestone.

## Summary

GuildTools is currently a working .NET/Avalonia shell with a substantial domain Core implementation. It is not yet a map editor: no map canvas, SkiaSharp rendering, editor tools, or visual map editing are implemented.

The last verified state is:

- The `GuildTools.App` project builds and starts.
- The Avalonia main window opens.
- Spanish/English language selection works.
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
- The language selector updates the current culture.

## Not implemented

### Rendering

- Camera and viewport coordinate conversion.
- Pan and cursor-centered zoom.
- SkiaSharp map renderer.
- Room, wall, entity, and grid renderers.
- Object culling.
- PNG export.
- Rendering tests beyond the placeholder project.

### Editor

- Canvas host and input handling.
- Select/move tool.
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
- Map canvas in the main window.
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

Complete Phase 2 first:

1. Add a camera/viewport implementation in `GuildTools.Rendering`.
2. Add a minimal SkiaSharp renderer.
3. Add an Avalonia canvas host.
4. Render a known test map on the application window.
5. Implement pan and zoom.
6. Add focused rendering tests.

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
