# Project Guidelines

## Start Here

- Read `docs/006-current-state.md` for the verified implementation state, known gaps, and recommended next task.
- Read `docs/005-roadmap.md` before starting a roadmap phase.
- Read `docs/003-architecture.md` before changing project boundaries or dependencies.
- Read `docs/004-data-model.md` before changing map JSON or wall graph types.

## Current State

- Phase 1 Core work is substantially implemented.
- The Avalonia application shell starts, but it is not yet a map editor.
- Rendering and Editor projects are structural and should not be described as implemented.
- PNG export is a deliberate placeholder until Rendering is integrated.

## Project Conventions

- Use ASCII for source and documentation unless a file already uses Unicode for localization or existing prose.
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
