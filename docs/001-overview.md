# 001 — Overview

> Implementation status is tracked separately in [006 — Current Project State](006-current-state.md).

## 1. Purpose

**Guildarf's tools for everything** is a cross-platform desktop application for **TTRPG Game Masters** that centralizes, in a single environment, every tool needed to run a game: maps, notes, turn management, inventory, dice, etc.

Inspired by tools like *MITHOS: GM's TTRPG Toolkit*, the product is conceived as a **modular workspace** over an **infinite canvas**, where each utility is an independent window that the GM opens, moves, resizes, and organizes to their liking.

## 2. Product goals

| Goal | Priority |
|---|---|
| Complete map editor (rooms, walls, entities, decoration) | 🔴 High (MVP) |
| Infinite canvas with free windows (2D window manager style) | 🟡 Medium (post-MVP) |
| Modular plugin architecture (every tool = a module) | 🔴 High (design from day one) |
| Multiple workspaces / presets (combat, story, dungeons...) | 🟡 Medium |
| Turn & initiative management | 🟢 Low (future) |
| Independent inventory | 🟢 Low (future) |
| Obsidian integration (configurable vault) | 🟢 Low (future) |
| Export notes/markdown from the map | 🟢 Low (future) |

## 3. Scope — MVP (v0.1)

The **first deliverable milestone** is limited exclusively to the **dungeon/room map editor**:

### Included in the MVP

- **Select/Move tool**: selection and dragging of rooms, free walls, and entities.
- **Draw rooms tool**: creation of rooms as closed boundaries — any polygon shape (rectangle is a quick-draw special case).
- **Freehand walls tool**: freehand or segment-based walls (caves, organic shapes).
- **Edge subdivision**: grab a virtual point on a straight wall segment and drag it — the edge splits into two edges joined at a new node (a 2-point line becomes 2 lines at an angle). Applies to both room boundaries and free walls.
- **Optional grid** with snapping and measurement units in feet (5 ft/cell).
- **Fixed layers by type**: Background, Rooms, Free Walls, Entities, Overlays.
- **Save in standard JSON format** and **PNG export**.

### NOT included in the MVP (later versions)

- Doors and windows.
- Decoration and asset system (library, import, `.zip` packs).
- Distance measurement tool.
- User groups/layers (Photoshop style).
- Infinite canvas with free windows.
- Turn management, inventory, Obsidian integration.
- Dice roller, character sheets, and other modules.

> ⚠️ **Scope decision**: all items NOT included in the MVP are still accounted for in the architecture (contracts, interfaces, services) even though they are not implemented.

## 4. Design principles

1. **Zero learning curve for the GM**: the tool must feel natural from first use.
2. **Performance over aesthetics**: large maps with smooth zoom and continuous rendering.
3. **Strict separation of logical layers**: engine ≠ model ≠ rendering ≠ UI.
4. **Data independent of the tool**: the map is saved as an artifact; the workspace only stores layouts.
5. **Plugin extensibility**: the base application only knows what a *module* is and how to display it.
6. **No network dependency**: everything works offline (user assets live on their own machine).

## 5. Target users

| Profile | Need |
|---|---|
| **D&D 5e GM** (primary) | Dungeon maps, tactical combat, 5 ft grid |
| **Other TTRPG GMs** | Exploration maps, campaign management |
| **Content creator** | Export maps to PNG for campaigns/posts |
| **Obsidian hybrid GM** | Integrate maps with their note vault |

## 6. Competition / References

| Tool | What it offers | Guildarf's tools difference |
|---|---|---|
| **MITHOS** | Infinite canvas + tool windows | Seeks native integration (Avalonia/Skia) instead of web |
| **Dungeondraft** | Dungeon map editor | Map only, not a modular workspace |
| **Inkarnate / Wonderdraft** | World maps with artistic style | Focus on dungeons and tactical combat, offline, for GMs |
| **Foundry VTT** | Full VTT in the browser | An *authoring/organization* tool for the GM, not an online VTT |

## 7. Key decisions (decision log)

| # | Decision | Rationale |
|---|---|---|
| D1 | **Cross-platform desktop** (not web) | Performance, offline, local file access |
| D2 | **C# + .NET 9 + Avalonia UI** | Real cross-platform, SkiaSharp for 2D rendering, strong typing, mature ecosystem |
| D3 | **Hybrid grid (optional)** | Free-form design flexibility + alignment aid when needed |
| D4 | **Fixed layers + user groups (future)** | Engine structure + free user organization (Photoshop style) |
| D5 | **JSON as the save format** | Inspectable, versionable, easy to migrate, native .NET ecosystem with System.Text.Json |
| D6 | **Map = artifact isolated from workspace** | Allows the map to live independently of the UI (future: Obsidian, multi-scene) |
| D7 | **MVVM + CommunityToolkit** | De facto standard in Avalonia, testability, UI/logic separation |
| D8 | **Bilingual UI with i18n** | English + Spanish from the start (no late migration) |