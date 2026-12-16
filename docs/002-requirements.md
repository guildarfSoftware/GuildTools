# 002 — Requirements

> **Priority convention**: `MUST` (MVP essential), `SHOULD` (important, post-MVP v1.x), `MAY` (desirable, v2+).

## 1. Functional requirements

### 1.1. Canvas rendering (MVP)

| ID | Requirement | Priority |
|---|---|---|
| FR-01 | The map canvas renders continuously with SkiaSharp | MUST |
| FR-02 | Smooth zoom (centered on cursor) with configurable range (e.g., 10% – 800%) | MUST |
| FR-03 | Pan/scroll the canvas via background drag or space + mouse | MUST |
| FR-04 | Efficient rendering with culling of out-of-view items | MUST |
| FR-05 | Stable rendering quality at very large map resolutions | MUST |

### 1.2. Grid

| ID | Requirement | Priority |
|---|---|---|
| FR-10 | Optional grid: can be visually toggled on/off | MUST |
| FR-11 | Optional snapping: automatic alignment to the grid when moving/drawing | MUST |
| FR-12 | Configurable cell size (default 5 ft/cell, D&D style) | MUST |
| FR-13 | The grid adapts dynamically to zoom level (does not over-clutter) | MUST |
| FR-14 | Units displayed in feet when the grid is active | SHOULD |

### 1.3. Rooms

A **room** is defined by a **closed boundary** — a `WallGraph` forming a single closed cycle. This allows **any polygon shape** (rectangle, L-shape, irregular cave room, etc.). The rectangle is just a special case with 4 nodes.

| ID | Requirement | Priority |
|---|---|---|
| FR-20 | Create rooms by drawing a closed boundary (rectangle is a quick-draw special case) | MUST |
| FR-21 | Edit room boundary nodes individually (move, add, remove) | MUST |
| FR-22 | Move rooms freely by dragging | MUST |
| FR-23 | Select rooms by click (bring to front, highlight selection) | MUST |
| FR-24 | Delete selected rooms (Delete key or button) | MUST |
| FR-25 | Duplicate rooms (Ctrl+D) | SHOULD |
| FR-26 | Rooms can have name, fill color, and wall thickness/color | SHOULD |
| FR-27 | Room rotation | MAY |

### 1.4. Free walls

Free walls are `WallGraph` structures that can be an **open path**, a **tree** (branching), or a **closed loop**.

| ID | Requirement | Priority |
|---|---|---|
| FR-30 | Draw freehand walls (cursor trail converted to a graph path) | MUST |
| FR-31 | Draw walls segment-by-segment (point-to-point mode with clicks) | MUST |
| FR-32 | Move/resize free walls | MUST |
| FR-33 | Select and delete free walls | MUST |
| FR-34 | Configurable wall thickness and color | SHOULD |

### 1.4b. Wall graph editing (edge subdivision)

| ID | Requirement | Priority |
|---|---|---|
| FR-35 | **Edge subdivision**: grab a virtual point on a straight wall segment and drag it — the edge splits into two edges joined at a new node (a 2-point line becomes 2 lines at an angle) | MUST |
| FR-36 | Edge subdivision applies to **both** room boundaries and free walls | MUST |
| FR-37 | A virtual node handle appears when hovering over an edge (not on an existing node) | MUST |
| FR-38 | Move individual wall nodes by dragging | MUST |
| FR-39 | Add a node connected to an existing node (branching / T-junction) | SHOULD |
| FR-40 | Remove a node with automatic edge repair (reconnection or edge removal) | SHOULD |
| FR-41 | Graph operations (subdivide, move node, add node, remove node) are undoable | MUST |

### 1.5. Entities (tokens)

| ID | Requirement | Priority |
|---|---|---|
| FR-42 | Place entities (tokens: players/NPCs) as labeled circles | MUST |
| FR-43 | Move entities across the canvas | MUST |
| FR-44 | Select, delete, and duplicate entities | MUST |
| FR-45 | Basic entity properties: name, color, radius/shape | SHOULD |
| FR-46 | Entities have a position in world space | MUST |

> ⚠️ Note: the MVP covers minimal entities (circle + label). The advanced token system (HP, states) is out of scope.

### 1.6. Selection / Tools

| ID | Requirement | Priority |
|---|---|---|
| FR-50 | Toolbar with: Select, Draw room, Free wall, Eraser | MUST |
| FR-51 | Keyboard shortcuts: V (select), R (room), P (free wall), Del (delete) | SHOULD |
| FR-52 | Multi-select rectangle (marquee) | SHOULD |
| FR-53 | Space-bar temporary pan shortcut | SHOULD |
| FR-54 | Undo/Redo | SHOULD (post-MVP if time does not allow) |

### 1.7. Persistence

| ID | Requirement | Priority |
|---|---|---|
| FR-60 | Save map in standard JSON format (`.json`) | MUST |
| FR-61 | Open/load map from JSON file | MUST |
| FR-62 | Save with versioned data structure (`version` field in the JSON) | MUST |
| FR-63 | Export map as PNG image (configurable resolution) | MUST |
| FR-64 | Quick save (Ctrl+S) and save as (Ctrl+Shift+S) | MUST |
| FR-65 | Unsaved-changes warning on close (dialog) | MUST |

### 1.8. User interface (MVP)

| ID | Requirement | Priority |
|---|---|---|
| FR-70 | Main window with: toolbar, canvas, and layers panel | MUST |
| FR-71 | Layers panel with per-type visibility (Background, Rooms, Walls, Entities, Overlays) | MUST |
| FR-72 | Properties panel for the selected item (name, color, position, size) | MUST |
| FR-73 | UI fully in English and Spanish (i18n) with a language selector | MUST |
| FR-74 | Status bar with cursor position and current zoom | SHOULD |

### 1.9. Post-MVP (v1.x)

| ID | Requirement | Priority |
|---|---|---|
| FR-80 | Doors and windows placeable on room walls | SHOULD |
| FR-81 | Decoration system: built-in library + import of user images | SHOULD |
| FR-82 | Asset packs (folders / `.zip` archives with sprites) | SHOULD |
| FR-83 | Distance measurement tool (visual, in feet) | SHOULD |
| FR-84 | User groups/layers (Photoshop style) | SHOULD |
| FR-85 | Inter-module communication channel (for future workspace) | SHOULD |

### 1.10. Future (v2+)

| ID | Requirement | Priority |
|---|---|---|
| FR-90 | Infinite canvas with floating/resizable windows (workspace) | MAY |
| FR-91 | Scene presets/tabs (combat, story, dungeon...) | MAY |
| FR-92 | Turn & initiative management | MAY |
| FR-93 | Independent inventory | MAY |
| FR-94 | Obsidian integration (configurable vault, export notes/markdown) | MAY |
| FR-95 | Third-party plugin API | MAY |

## 2. Non-functional requirements

| ID | Requirement | Priority |
|---|---|---|
| NFR-01 | **Performance**: 60 fps on canvas with 1,000+ objects (V) | MUST |
| NFR-02 | **Cross-platform**: Windows 10/11, Linux (major distros), macOS (Intel + Apple Silicon) | MUST |
| NFR-03 | **Offline**: no network dependency to function | MUST |
| NFR-04 | **Memory**: moderate usage (target < 1 GB on typical maps) | SHOULD |
| NFR-05 | **Privacy**: no telemetry; user data is local | MUST |
| NFR-06 | **Data portability**: open, documented, exportable JSON format | MUST |
| NFR-07 | **Testability**: UI-free core (Core), covered by unit tests | MUST |
| NFR-08 | **Accessibility**: keyboard shortcuts for all primary actions | SHOULD |
| NFR-09 | **Backup-friendly**: the map is a standard `.json` file (easy copies, diffs, version control) | MUST |
| NFR-10 | **Recovery**: optional temporary save/autosave on unexpected close | MAY |

## 3. Usage scenarios (example cases)

### US-01: Create a 3-room dungeon

1. The GM creates a new map.
2. Enables the grid (5 ft).
3. With "Draw room" draws 3 connected rectangles.
4. With "Free wall" draws a curved corridor between two rooms.
5. Moves a room by dragging; snapping aligns it.
6. Saves as `dungeon-level1.json`.

### US-02: Prepare a combat scene

1. Opens the saved map.
2. Places 5 entities (4 players + 1 NPC).
3. Adjusts colors and labels from the properties panel.
4. Exports to PNG to share with the group.

### US-03: Redesign a room

1. Selects an existing room.
2. Drags a corner handle to enlarge it.
3. Duplicates the room (Ctrl+D) and relocates it.
4. Toggles the "Rooms" layer (visibility) to review the background.

### US-04: Subdivide a wall edge

1. Selects the Select/Move tool.
2. Hovers over a straight wall segment (not on an existing node) — a virtual node handle appears.
3. Clicks and drags the virtual handle — the edge splits into two edges joined at a new node.
4. Continues dragging to shape the new angle (e.g., turning a straight wall into a corner).
5. Undoes the operation (Ctrl+Z) and redoes it (Ctrl+Y) to verify the graph operations are undoable.

## 4. Constraints and assumptions

| # | Constraint / Assumption |
|---|---|
| C1 | The MVP does not include a VTT (online play): it is a *GM authoring* tool |
| C2 | The MVP does not implement the free-window canvas: the map occupies the main editor, but the internal design allows migrating it to the future workspace window |
| C3 | No telemetry or user account in the MVP |
| C4 | Assets (when they exist) are stored as local file references or embedded in JSON (decision TBD in v1.x) |
| C5 | Number format: decimal dot `.` independent of the system culture (invariant in serialization) |