# Project Guidelines

## Start Here

- Read `docs/006-current-state.md` for the verified implementation state, known gaps, and recommended next task.
- Read `docs/005-roadmap.md` before starting a roadmap phase.
- Read `docs/003-architecture.md` before changing project boundaries or dependencies.
- Read `docs/004-data-model.md` before changing map JSON or wall graph types.

## Current State

- Phase 1 Core is substantially implemented and Phase 2/3 work exists on feature branches.
- Do not assume every feature branch is merged into `master`.
- The current map editor supports select/move, room drawing, free walls, eraser, edge subdivision, marquee, node drag, and basic selection commands on the relevant feature branch.
- Rendering branches may contain camera, viewport, entity/free-wall renderers, culling, and PNG export, but verify their merge state before relying on them.
- PNG export remains blocked until the Rendering implementation is merged and wired to `MapFileService`.
- Verification on this branch: App builds; Core 5 tests, Editor 29 tests, Rendering 5 tests pass (counts may grow).

## Project Conventions

- Use ASCII for source and documentation unless a file already uses Unicode for localization or existing prose.
- Make small, single-purpose commits and add focused tests with each implementation change.
- Run `git status --short --branch` and `git branch -vv` before editing. Do not assume feature branches are merged into `master`.
- Keep UI code in `GuildTools.App`, domain logic in `GuildTools.Core`, rendering in `GuildTools.Rendering`, and tool/session logic in `GuildTools.Editor`.
- Preserve the versioned JSON contract and culture-invariant numeric serialization.
- Add or update focused tests with every implementation change.
- Do not mark a roadmap task complete until it has executable verification.

## Verification

Use the project-specific commands below; they work independently of the solution-wide VS Code/MSBuild environment issue.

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
