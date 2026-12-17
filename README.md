# Guildarf's tools for everything

**Guildarf's tools for everything** is a cross-platform desktop application (Windows, Linux, macOS) designed for **TTRPG Game Masters** (D&D, and any other tabletop role-playing game).

Inspired by *MITHOS: GM's TTRPG Toolkit*, the long-term vision is a **modular workspace** over an **infinite canvas** where independent windows open for each tool: map editor, notes (Obsidian), turn manager, inventory, dice roller, etc.

> **Current status**: Phase 1 (Domain Core) is substantially implemented and the Avalonia window starts correctly. Rendering and editor tools remain pending. See [Current project state](docs/006-current-state.md) for verified implementation details and known limitations.

> **Language note**: All documentation and code are written in English to foster future open-source collaboration. The only non-English content in the codebase is the localization resource files (e.g., `es.resjson`) that power the bilingual UI.

---

## 🎯 Vision

- **Infinite canvas** with floating, resizable, draggable windows (2D *window manager* style).
- **Presets / tabs**: multiple independent workspaces (e.g., "Combat scene", "Story scene", "Dungeon level 1").
- **Modular (plugin) architecture**: every tool is an independent module with well-defined contracts.
- **Data independence**: the map, notes, and other modules persist their data in isolation. The workspace only stores the *layout*.

## 🗺️ First milestone (MVP): Map Editor

### MVP Tools

| Tool | Description |
|---|---|
| **Select / Move** | Select and drag rooms, free walls, and entities across the canvas |
| **Draw rooms** | Create rooms as closed boundaries — any polygon shape (rectangle is a quick-draw special case) |
| **Freehand walls** | Draw walls freehand or segment-by-segment for caves and organic shapes |
| **Edge subdivision** | Grab a virtual point on a straight wall segment and drag it — the edge splits into two edges joined at a new node (a 2-point line becomes 2 lines at an angle) |

### Grid System

- **Hybrid**: free-form design in continuous positions, with an **optional grid** as a visual aid.
- **Optional snapping** to the grid to align entities when enabled by the user.
- Measurement units in **D&D feet (5 ft/cell)** when the grid is active.

### Layer System (MVP)

**Fixed layers by content type** defined by the engine:

1. **Background**
2. **Rooms** (walls)
3. **Free walls**
4. **Entities** (players, NPCs, tokens)
5. **Overlays** (measurements, temporary lines)

> In future versions: **user-defined groups/layers** (Photoshop-style) to organize entities and decoration.

### Persistence

- **Standard JSON format** (`.json`): full serialization of the data model.
- **PNG image export** of the map (configurable resolution).

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| UI Framework | **Avalonia UI 11** (.NET 9) |
| Rendering | **SkiaSharp** (2D vector backend) |
| Architecture | **MVVM** (CommunityToolkit.Mvvm) |
| Language | **C# 13** |
| Platforms | Windows, Linux, macOS |
| UI | **Bilingual** (English / Español) with i18n |
| VCS | **Git** |

## 🏗️ Architecture (summary)

```
Guildarf's tools for everything
│
├── src/
│   ├── GuildTools.Core/           ← Data model, domain, editor engine (no UI)
│   ├── GuildTools.Rendering/      ← SkiaSharp rendering (Avalonia-independent)
│   ├── GuildTools.Editor/         ← Editor tool logic (selection, drawing, ...)
│   ├── GuildTools.Workspace/      ← (Future) Infinite canvas and window system
│   ├── GuildTools.Plugins/        ← (Future) Module/plugin contracts
│   └── GuildTools.App/            ← Avalonia project: UI, windows, i18n, orchestration
│
└── docs/
    ├── 001-overview.md            ← Vision, goals, and scope
    ├── 002-requirements.md        ← Functional and non-functional requirements
    ├── 003-architecture.md        ← Detailed technical architecture
    ├── 004-data-model.md          ← Map data model (JSON)
    ├── 005-roadmap.md             ← Phased roadmap
    └── 006-current-state.md       ← Verified state and remaining work
```

## 📚 Documentation

| Document | Content |
|---|---|
| [Overview](docs/001-overview.md) | Vision, goals, MVP scope, and future |
| [Requirements](docs/002-requirements.md) | Detailed functional & non-functional requirements |
| [Architecture](docs/003-architecture.md) | Layered technical architecture, decisions, and rationale |
| [Data model](docs/004-data-model.md) | JSON map file format specification |
| [Roadmap](docs/005-roadmap.md) | Development phases and planning |
| [Current project state](docs/006-current-state.md) | Verified implementation state, gaps, and next task |

---

## 🚀 Project status

- [x] Requirements and architecture documentation
- [x] Repository and .NET solution initialization
- [x] Avalonia application shell and bilingual language selector
- [x] Core models, JSON persistence, validation, geometry, snapping, and wall graph operations
- [ ] Rendering/PNG feature set — still pending merge or integration
- [ ] Editor MVP — substantially implemented across feature branches
- [ ] UI integration — complete menus, panels, and workflows remain pending
- [ ] Functional MVP v0.1

Verified baseline: App builds; Core 5 tests, Editor 29 tests, and Rendering 5 tests pass. Feature branches must be reconciled before marking the implementation complete.