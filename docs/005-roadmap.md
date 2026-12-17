# 005 — Roadmap

> Phased planning. Each phase delivers functional value and lays the foundation for the next.

---

## Phase 0 — Foundation (Setup)

**Status: substantially complete.** The solution and application shell exist; repository build and test automation remain to be finished.

**Goal**: project infrastructure ready and verifiable.

| Task | Detail |
|---|---|
| 0.1 | [Done] Initialize Git repository with `.gitignore` (`.NET`, `obj/`, `bin/`, `.vs/`) |
| 0.2 | [Done] Create `GuildTools.sln` solution with the base projects (Core, Rendering, Editor, App) |
| 0.3 | [Done] Configure the `net9.0` target framework for the current projects |
| 0.4 | [Partial] Avalonia 11, CommunityToolkit.Mvvm, DependencyInjection, and SkiaSharp references are present; integration remains incomplete on `master` |
| 0.5 | [Done] Create test projects (xUnit + FakeItEasy) for Core/Editor/Rendering |
| 0.6 | [Not started] Basic CI: build + test on all 3 platforms |
| 0.7 | [Done] Avalonia main window and MVVM structure wired up |
| 0.8 | [Done] Minimal i18n system (ES/EN) with language selector |

**Exit criteria**: the app compiles, opens a window, and tests run green.

---

## Phase 1 — Domain Core (Core)

**Status: substantially complete, with test coverage gaps.** JSON round-trip and the main model/service implementations exist, but some graph, validation, geometry, and persistence behaviors still need more coverage.

**Goal**: complete data model and functional persistence.

| Task | Detail |
|---|---|
| 1.1 | [Done] Implement model classes: `Map`, `Room`, `FreeWall`, `WallGraph`, `WallNode`, `WallEdge`, `Entity`, `Layer`, `GridSettings`, `CameraState` |
| 1.2 | [Partial] Implement `MapSerializer` v1 + `MapFileService` save/open; PNG export is pending |
| 1.3 | [Done] Implement `MapValidationService` |
| 1.4 | [Done] Implement `GeometryService` |
| 1.5 | [Done] Implement `ISnappingService` |
| 1.6 | [Done] Implement `WallGraphService` operations |
| 1.7 | [Partial] Unit test projects exist, but service/model coverage is incomplete |
| 1.8 | [Done] Define `IModuleContract` and `IEventBus` contracts |

**Exit criteria**: `Core` works standalone without UI; save/open round-trip passes tests; documented JSON is correct.

---

## Phase 2 — Rendering (Rendering)

**Status: first slice implemented.** Camera/viewport transforms, a SkiaSharp MapRenderer, grid rendering, and an Avalonia canvas host with pan/zoom demo are present.

**Goal**: draw the map with SkiaSharp with smooth zoom/pan.

| Task | Detail |
|---|---|
| 2.1 | [Partial] Implement `Camera` and `Viewport` (world ↔ screen conversion, cursor-centered zoom) |
| 2.2 | [Partial] Implement `MapRenderer`; background, grid, and demo room are present; full layered composition remains |
| 2.3 | Implement `RoomRenderer`, `FreeWallRenderer`, `EntityRenderer`, `GridRenderer` |
| 2.4 | Implement pan (background drag) and zoom (mouse wheel) |
| 2.5 | Implement `CullingService` (discard out-of-view objects) |
| 2.6 | Implement `PngExporter` (PNG export with configurable resolution, full map) |
| 2.7 | Rendering tests (golden files or camera/transform logic tests) |

**Exit criteria**: the canvas shows a test map, smooth zoom/pan, active culling, correct PNG export.

---

## Phase 3 — Editor (MVP tools)

**Goal**: the three MVP tools operational.

| Task | Detail |
|---|---|
| 3.1 | [Partial] Implement `ITool`, `ToolManager`, `EditorContext`, `EditorSession` |
| 3.2 | [Partial] Implement `SelectMoveTool`; exact edge targeting, snapped room/entity previews, live edge split preview, and node drag are present |
| 3.3 | [Partial] Implement `DrawRoomTool` (rectangle quick-draw and optional snapping are present; closed polygon drawing remains) |
| 3.4 | [Done] Implement `FreeWallTool` (snapped segment polyline, freehand trail capture, and canvas preview are present) |
| 3.5 | [Done] Implement `EraserTool` for rooms, free walls, and entities with undo |
| 3.6 | [Partial] Implement `SelectionService` single/multi selection, marquee hit-testing, and compound selection movement |
| 3.7 | [Partial] Implement `CommandHistory`; generic history plus multi-selection move/delete/duplicate, room/entity/node move, add/remove, and edge subdivision are present |
| 3.8 | [Partial] Implement **edge subdivision UX**: exact edge hit-test, split preview, and release commit are implemented; visual polish remains |
| 3.9 | Entity support (place, move, delete minimal tokens) |
| 3.10 | Functional grid (snapping active in tools) + layers with visibility |

**Exit criteria**: a complete map can be created (rooms + walls + entities), everything movable, with undo/redo and save/open.

---

## Phase 4 — Avalonia UI (App)

**Goal**: usable interface with all MVP features accessible.

| Task | Detail |
|---|---|
| 4.1 | Integrate `CanvasHost` (Avalonia host → SkiaSharp renderer) |
| 4.2 | Implement tool panel (Select, Room, Free wall, Eraser) with shortcuts |
| 4.3 | [Partial] Implement layers panel (fixed type visibility/lock; user-defined layers remain) |
| 4.4 | [Partial] Implement properties panel (map/grid and selected room/entity name/basic values) |
| 4.5 | [Partial] New, Open, Save, Save As and native dialogs are present on the persistence feature branch; close confirmation is separate |
| 4.6 | Status bar (cursor position, zoom, grid unit) |
| 4.7 | Complete ES/EN i18n applied to the full UI |
| 4.8 | Unsaved-changes confirmation dialog on close |
| 4.9 | Persistent app settings (language, last directory, render preferences) |

**Exit criteria**: a GM can use the app end-to-end without touching code.

---

## Phase 5 — Polish and v0.1 release

**Goal**: stabilize, optimize, and ship the MVP.

| Task | Detail |
|---|---|
| 5.1 | Performance optimization (verify targets from section 11 of 003-architecture.md) |
| 5.2 | UX polish: cursors, visual feedback, clear selection, tooltips |
| 5.3 | Integration tests (Editor + Rendering + Persistence) |
| 5.4 | Cross-platform packaging: Windows installer (MSI/InnoSetup), Linux AppImage/Flatpak, macOS dmg |
| 5.5 | User documentation (quick start guide, screenshots) |
| 5.6 | Release **v0.1.0** |

**Exit criteria**: installable on all 3 platforms, no blockers, documented.

---

## Phase 6 — Post-MVP (v1.x)

| Priority | Feature | Key details |
|---|---|---|
| High | **Decoration & assets** | Built-in library + user image import + `.zip` packs |
| High | **Doors and windows** | Placeable on room walls, configurable width and style |
| High | **User groups/layers** | User-defined layers (Photoshop style) with name, Z-order, grouping |
| Medium | **Distance measurement** | Visual tool with D&D units (feet) |
| Medium | **Embedded asset system** | Decide: local file references vs embedded in JSON |
| Medium | **Configurable shortcuts** | Customizable keymap |

---

## Phase 7 — Future (v2+)

| Feature | Dependencies |
|---|---|
| **Infinite canvas workspace** with floating windows | Module contracts (already in Core), custom window system |
| **Scene presets/tabs** (combat, story, dungeon) | Workspace (Phase 7) |
| **Turn & initiative management** | Workspace + EventBus |
| **Independent inventory** | Workspace |
| **Obsidian integration** (configurable vault, export notes/markdown) | Workspace, EventBus, JSON persistence |
| **Third-party plugin API** | Consolidated module contracts |

---

## Technical priority order (if time is limited)

1. **Phase 1 (Core)** → highest design risk, blocks everything.
2. **Phase 2 (Rendering)** → validate SkiaSharp render performance early.
3. **Phase 3 (Editor)** → the core product experience.
4. **Phase 4 (UI)** → without UI there is no usable product.
5. **Phase 5 (Release)** → ship the MVP.

---

## Estimated timeline (indicative)

| Phase | Estimate |
|---|---|
| Phase 0 — Foundation | 1–3 days |
| Phase 1 — Core | 1–2 weeks |
| Phase 2 — Rendering | 1–2 weeks |
| Phase 3 — Editor | 2–3 weeks |
| Phase 4 — UI | 2–3 weeks |
| Phase 5 — Polish + v0.1 | 1–2 weeks |
| **Total v0.1** | **~2–3 months** (part-time) |

> ⚠️ Estimates are indicative and assume a single part-time developer. They will be recalibrated after Phase 0.