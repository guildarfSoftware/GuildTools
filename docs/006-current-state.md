# 006 — Current Project State

> Verification snapshot dated 2026-12-17. Update this document after each completed phase or major milestone.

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

## Verified gaps

### Rendering and export

- `MapRenderer` exists and draws the demo room topology correctly after subdivision.
- Free-wall, entity, culling, and PNG export implementations exist on feature branches but are not all confirmed merged into `master`.
- `MapFileService.ExportPngAsync` still throws `NotImplementedException` until Rendering is injected or delegated into Core.
- Rendering golden/integration tests remain incomplete.

### Editor

- Implemented: select/move, room quick-draw, free-wall segment/freehand tools, eraser, wall graph editing, node drag, edge subdivision, marquee hit-testing, selection commands, and undo/redo.
- Remaining: closed-polygon room UX polish, visual marquee rendering improvements, free-wall removal edge cases, and complete live preview consistency.
- Free-wall, entity, and selection work exists across feature branches; branch merge state must be checked before starting implementation.

### UI and persistence

- Implemented on relevant branches: tool panel, fixed layers panel, basic properties, status bar, native JSON open/save dialogs, keyboard shortcuts, and unsaved-close dialog.
- Remaining: persistent app settings, complete UI localization, native export menu integration, and unsaved-dirty updates for every editor mutation.
- JSON round-trip is verified, but save/load UI integration needs end-to-end tests.

## Important TODO

- Replace `MapFileService.ExportPngAsync` placeholder with a Rendering delegation or an injected exporter contract.
- Merge and reconcile `agent/entity-rendering`, `agent/persistence-ui`, `agent/close-status-ui`, `agent/layers-properties`, and `agent/free-wall-tool` before marking features complete.
- Complete `RoomRenderer`, `FreeWallRenderer`, `EntityRenderer`, `GridRenderer`, `CullingService`, and PNG export integration.
- Fix nullable-reference warnings in `WallGraphService` and `MapValidationService`.
- Replace obsolete `SKPath.MoveTo`, `LineTo`, and `Close` calls with the supported Skia API.
- Resolve the C# DevKit/MSBuild solution-build issue or document it in CI.

## Known verification issues

- Individual project builds pass.
- `GuildTools.Core.Tests`, `GuildTools.Editor.Tests`, and `GuildTools.Rendering.Tests` pass as separate projects.
- Building the whole solution from VS Code currently reports a C# DevKit/MSBuild `System.Runtime, Version=10.0.0.0` load issue.
- Core builds with nullable-reference warnings in geometry/wall graph validation code.
- Editor and Rendering test projects contain placeholder tests.

## Recommended next task

Use this order to continue safely:

1. Merge or reconcile the existing feature branches into `master` without rewriting unrelated code.
2. Resolve one integration at a time: persistence, close/status, layers/properties, entity/rendering, and free-wall.
3. Replace `MapFileService.ExportPngAsync` placeholder after Rendering is merged.
4. Complete culling and focused integration tests.
5. Run the three test projects and App build before marking the phase complete.

Do not start a new roadmap phase until the current branch merge state is explicit and the build/test baseline is reproduced.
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
