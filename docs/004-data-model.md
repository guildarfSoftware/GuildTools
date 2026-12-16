# 004 — Data Model (Map JSON Format)

## 1. Overview

The map is saved as a **standard `.json` file** (no custom extension). The format is identified by a `format` field:

- **Open and documented** (this document is the specification).
- **Versioned** (`version` field) to allow future migrations.
- **Culture-invariant** (decimal dot numbers, independent of the system).
- **Extensible** (the schema supports additional fields without breaking compatibility).

## 2. Core concept: walls as a graph

Walls are modeled as a **graph of nodes and edges**, not as a flat list of points. This enables:

- **Edge subdivision**: grab a virtual point on a straight segment and drag it — the edge splits into two edges joined at a new node (a 2-point line becomes 2 lines at an angle).
- **Branching**: walls can form T-junctions and complex networks.
- **Node editing**: individual vertices can be moved, added, or removed.
- **Unified structure**: rooms and free walls both use the same graph primitives.

```
WallGraph
├── Nodes: [{ id, position }, ...]
└── Edges: [{ id, startNodeId, endNodeId }, ...]

Example — a 2-point wall being subdivided:

Before:  n1 ──────── e1 ──────── n2
After:   n1 ── e1 ── n3 ── e2 ── n2
                    ▲
                    └─ new node created by dragging the virtual midpoint
```

## 3. Root structure

```json
{
  "format": "guild-tools-map",
  "version": 1,
  "map": {
    "id": "map-uuid",
    "name": "Dungeon Level 1",
    "createdAt": "2026-08-05T17:00:00Z",
    "modifiedAt": "2026-08-05T17:00:00Z",
    "grid": {},
    "camera": {},
    "layers": [],
    "rooms": [],
    "freeWalls": [],
    "entities": []
  }
}
```

| Field | Type | Description |
|---|---|---|
| `format` | string | Format identifier (`"guild-tools-map"`) — validates that the file is a Guildarf's tools map |
| `version` | int | Schema version (current: `1`) |
| `map` | object | Container for all map data |

---

## 4. Grid

```json
"grid": {
  "isEnabled": true,
  "snappingEnabled": true,
  "cellSizeFeet": 5,
  "pixelsPerFoot": 20
}
```

| Field | Type | Default | Description |
|---|---|---|---|
| `isEnabled` | bool | `false` | Shows or hides the grid visually |
| `snappingEnabled` | bool | `false` | Enables/disables grid alignment when moving/drawing |
| `cellSizeFeet` | number | `5` | Cell size in feet (D&D standard: 5 ft) |
| `pixelsPerFoot` | number | `20` | World resolution: pixels per foot (defines the natural zoom level) |

**Note**: Physical world resolution is derived: `cellSizePx = cellSizeFeet * pixelsPerFoot` (e.g., 5 ft → 100 px).

---

## 5. Camera

```json
"camera": {
  "x": 1200.0,
  "y": 800.0,
  "zoom": 1.0
}
```

| Field | Type | Description |
|---|---|---|
| `x` | number | Camera center X position (world space) |
| `y` | number | Camera center Y position (world space) |
| `zoom` | number | Viewport zoom level (1.0 = natural scale) |

> The camera is saved so the GM reopens the map where they left it.

---

## 6. Layers

```json
"layers": [
  { "type": "background", "isVisible": true, "isLocked": false },
  { "type": "rooms",      "isVisible": true, "isLocked": false },
  { "type": "freeWalls",  "isVisible": true, "isLocked": false },
  { "type": "entities",   "isVisible": true, "isLocked": false },
  { "type": "overlays",   "isVisible": true, "isLocked": false }
]
```

| Field | Type | Description |
|---|---|---|
| `type` | enum string | `background`, `rooms`, `freeWalls`, `entities`, `overlays` |
| `isVisible` | bool | Layer visibility in the render |
| `isLocked` | bool | Locks editing of the layer's elements |

> **Future (v1.x)**: layers may have `name`, `groupId`, additional `zIndex`, and be user-defined (Photoshop style). The schema supports adding them without breaking `version`.

---

## 7. Wall graph primitives

### 7.1. WallNode

```json
{ "id": "n1", "x": 100.0, "y": 100.0 }
```

| Field | Type | Description |
|---|---|---|
| `id` | string | Unique node identifier within the graph |
| `x` | number | X position in world space |
| `y` | number | Y position in world space |

### 7.2. WallEdge

```json
{ "id": "e1", "start": "n1", "end": "n2" }
```

| Field | Type | Description |
|---|---|---|
| `id` | string | Unique edge identifier within the graph |
| `start` | string | ID of the start node |
| `end` | string | ID of the end node |

> Edges are **undirected** in the data model (start/end is a serialization convenience). Graph operations treat them as bidirectional.

### 7.3. WallGraph

```json
"graph": {
  "nodes": [
    { "id": "n1", "x": 100.0, "y": 100.0 },
    { "id": "n2", "x": 500.0, "y": 100.0 }
  ],
  "edges": [
    { "id": "e1", "start": "n1", "end": "n2" }
  ]
}
```

| Field | Type | Description |
|---|---|---|
| `nodes` | WallNode[] | All vertices of the graph |
| `edges` | WallEdge[] | All segments connecting nodes |

**Invariants**:
- Every edge references existing node IDs (`start`/`end` must be in `nodes`).
- A node may be referenced by zero or more edges (isolated nodes are allowed but discouraged).
- No duplicate node IDs or edge IDs within the same graph.
- No duplicate edges between the same pair of nodes (no multi-edges in the MVP).

---

## 8. Rooms

A **room** is defined by a **closed boundary** — a `WallGraph` that forms a single closed cycle. This allows **any polygon shape** (rectangle, L-shape, irregular cave room, etc.). The rectangle is just a special case with 4 nodes.

```json
"rooms": [
  {
    "id": "room-001",
    "name": "Throne Room",
    "boundary": {
      "nodes": [
        { "id": "n1", "x": 200.0, "y": 150.0 },
        { "id": "n2", "x": 700.0, "y": 150.0 },
        { "id": "n3", "x": 700.0, "y": 550.0 },
        { "id": "n4", "x": 200.0, "y": 550.0 }
      ],
      "edges": [
        { "id": "e1", "start": "n1", "end": "n2" },
        { "id": "e2", "start": "n2", "end": "n3" },
        { "id": "e3", "start": "n3", "end": "n4" },
        { "id": "e4", "start": "n4", "end": "n1" }
      ]
    },
    "fillColor": { "r": 128, "g": 128, "b": 128, "a": 255 },
    "wallColor": { "r": 60,  "g": 60,  "b": 60,  "a": 255 },
    "wallThickness": 4.0
  }
]
```

| Field | Type | Description |
|---|---|---|
| `id` | string | Unique identifier (GUID or slug) |
| `name` | string | Visible room name |
| `boundary` | WallGraph | Closed cycle of nodes/edges defining the room perimeter |
| `fillColor` | RGBA color object | Floor fill color |
| `wallColor` | RGBA color object | Wall/perimeter color |
| `wallThickness` | number | Wall thickness in world pixels |

**Boundary invariants**:
- The boundary graph must form **exactly one closed cycle** (every node has degree 2).
- The cycle may be **any polygon** — convex or concave.
- **Edge subdivision** applies to room boundaries too: grabbing a virtual point on a boundary edge creates a new node, splitting the edge into two.

### Example — L-shaped room

```json
{
  "id": "room-002",
  "name": "L-Shaped Hall",
  "boundary": {
    "nodes": [
      { "id": "n1", "x": 100.0, "y": 100.0 },
      { "id": "n2", "x": 400.0, "y": 100.0 },
      { "id": "n3", "x": 400.0, "y": 300.0 },
      { "id": "n4", "x": 250.0, "y": 300.0 },
      { "id": "n5", "x": 250.0, "y": 500.0 },
      { "id": "n6", "x": 100.0, "y": 500.0 }
    ],
    "edges": [
      { "id": "e1", "start": "n1", "end": "n2" },
      { "id": "e2", "start": "n2", "end": "n3" },
      { "id": "e3", "start": "n3", "end": "n4" },
      { "id": "e4", "start": "n4", "end": "n5" },
      { "id": "e5", "start": "n5", "end": "n6" },
      { "id": "e6", "start": "n6", "end": "n1" }
    ]
  },
  "fillColor": { "r": 150, "g": 150, "b": 150, "a": 255 },
  "wallColor": { "r": 50, "g": 50, "b": 50, "a": 255 },
  "wallThickness": 4.0
}
```

### Color

```json
{ "r": 128, "g": 128, "b": 128, "a": 255 }
```

Values 0–255. The `a` (alpha) field is optional (default 255).

---

## 9. Free walls

A **free wall** is a `WallGraph` that can be an **open path**, a **tree** (branching), or a **closed loop**. Used for caves, organic shapes, corridors, and standalone walls.

```json
"freeWalls": [
  {
    "id": "wall-001",
    "graph": {
      "nodes": [
        { "id": "n1", "x": 100.0, "y": 100.0 },
        { "id": "n2", "x": 180.0, "y": 140.0 },
        { "id": "n3", "x": 300.0, "y": 120.0 }
      ],
      "edges": [
        { "id": "e1", "start": "n1", "end": "n2" },
        { "id": "e2", "start": "n2", "end": "n3" }
      ]
    },
    "color": { "r": 80, "g": 80, "b": 80, "a": 255 },
    "thickness": 5.0
  }
]
```

| Field | Type | Description |
|---|---|---|
| `id` | string | Unique identifier |
| `graph` | WallGraph | Nodes and edges of the wall structure |
| `color` | RGBA color | Stroke color |
| `thickness` | number | Stroke thickness in world pixels |

**Graph capabilities**:
- **Open path**: a simple chain of nodes (corridor, standalone wall).
- **Branching tree**: T-junctions and forks.
- **Closed loop**: a cycle (organic cave outline).
- **Edge subdivision**: grab a virtual point on any edge to create a new node.

### Example — branching wall (T-junction)

```json
{
  "id": "wall-002",
  "graph": {
    "nodes": [
      { "id": "n1", "x": 100.0, "y": 200.0 },
      { "id": "n2", "x": 300.0, "y": 200.0 },
      { "id": "n3", "x": 200.0, "y": 100.0 }
    ],
    "edges": [
      { "id": "e1", "start": "n1", "end": "n2" },
      { "id": "e2", "start": "n2", "end": "n3" }
    ]
  },
  "color": { "r": 70, "g": 70, "b": 70, "a": 255 },
  "thickness": 5.0
}
```

---

## 10. Entities (tokens)

```json
"entities": [
  {
    "id": "entity-001",
    "name": "Player 1",
    "position": { "x": 250.0, "y": 300.0 },
    "radius": 18.0,
    "color": { "r": 30, "g": 144, "b": 255, "a": 255 }
  }
]
```

| Field | Type | Description |
|---|---|---|
| `id` | string | Unique identifier |
| `name` | string | Label displayed under/above the token |
| `position` | Point | Token center in world space |
| `radius` | number | Circle radius in world pixels |
| `color` | RGBA color | Token fill color |

> **Future (v1.x)**: the entity will evolve into a token/character sheet with `stats`, `states`, `portrait`, `isPlayer`, etc.

---

## 11. Composite data types

### Point

```json
{ "x": 100.0, "y": 200.0 }
```

### ColorRGBA

```json
{ "r": 0, "g": 0, "b": 0, "a": 255 }
```

---

## 12. Coordinate space definition

- **Origin (0,0)**: top-left corner of the world.
- **X axis**: grows to the right.
- **Y axis**: grows downward (screen convention, natural for Skia/Avalonia).
- **Units**: abstract pixels of *world space* (`1 world px` = `1/pixelsPerFoot` feet).
- **Feet → px conversion**: `px = feet * pixelsPerFoot` (default 20 px/ft → 5 ft = 100 px).

---

## 13. Complete example

```json
{
  "format": "guild-tools-map",
  "version": 1,
  "map": {
    "id": "6f0a2c5e-8d1b-4a3b-9f0e-123456789abc",
    "name": "Crypt of the Forgotten King",
    "createdAt": "2026-08-05T17:30:00Z",
    "modifiedAt": "2026-08-05T17:45:00Z",
    "grid": {
      "isEnabled": true,
      "snappingEnabled": true,
      "cellSizeFeet": 5,
      "pixelsPerFoot": 20
    },
    "camera": { "x": 1200.0, "y": 600.0, "zoom": 1.0 },
    "layers": [
      { "type": "background", "isVisible": true, "isLocked": false },
      { "type": "rooms",      "isVisible": true, "isLocked": false },
      { "type": "freeWalls",  "isVisible": true, "isLocked": false },
      { "type": "entities",   "isVisible": true, "isLocked": false },
      { "type": "overlays",   "isVisible": true, "isLocked": true }
    ],
    "rooms": [
      {
        "id": "room-1",
        "name": "Entrance",
        "boundary": {
          "nodes": [
            { "id": "n1", "x": 100.0, "y": 100.0 },
            { "id": "n2", "x": 500.0, "y": 100.0 },
            { "id": "n3", "x": 500.0, "y": 400.0 },
            { "id": "n4", "x": 100.0, "y": 400.0 }
          ],
          "edges": [
            { "id": "e1", "start": "n1", "end": "n2" },
            { "id": "e2", "start": "n2", "end": "n3" },
            { "id": "e3", "start": "n3", "end": "n4" },
            { "id": "e4", "start": "n4", "end": "n1" }
          ]
        },
        "fillColor": { "r": 140, "g": 140, "b": 140, "a": 255 },
        "wallColor": { "r": 50, "g": 50, "b": 50, "a": 255 },
        "wallThickness": 4.0
      },
      {
        "id": "room-2",
        "name": "Throne Room",
        "boundary": {
          "nodes": [
            { "id": "n5", "x": 600.0, "y": 500.0 },
            { "id": "n6", "x": 1100.0, "y": 500.0 },
            { "id": "n7", "x": 1100.0, "y": 950.0 },
            { "id": "n8", "x": 600.0, "y": 950.0 }
          ],
          "edges": [
            { "id": "e5", "start": "n5", "end": "n6" },
            { "id": "e6", "start": "n6", "end": "n7" },
            { "id": "e7", "start": "n7", "end": "n8" },
            { "id": "e8", "start": "n8", "end": "n5" }
          ]
        },
        "fillColor": { "r": 160, "g": 120, "b": 80, "a": 255 },
        "wallColor": { "r": 40, "g": 30, "b": 20, "a": 255 },
        "wallThickness": 6.0
      }
    ],
    "freeWalls": [
      {
        "id": "wall-1",
        "graph": {
          "nodes": [
            { "id": "f1", "x": 500.0, "y": 250.0 },
            { "id": "f2", "x": 620.0, "y": 300.0 },
            { "id": "f3", "x": 600.0, "y": 520.0 }
          ],
          "edges": [
            { "id": "fe1", "start": "f1", "end": "f2" },
            { "id": "fe2", "start": "f2", "end": "f3" }
          ]
        },
        "color": { "r": 70, "g": 70, "b": 70, "a": 255 },
        "thickness": 5.0
      },
      {
        "id": "wall-2",
        "graph": {
          "nodes": [
            { "id": "f4", "x": 1000.0, "y": 400.0 },
            { "id": "f5", "x": 1050.0, "y": 380.0 },
            { "id": "f6", "x": 1120.0, "y": 430.0 },
            { "id": "f7", "x": 1080.0, "y": 500.0 }
          ],
          "edges": [
            { "id": "fe3", "start": "f4", "end": "f5" },
            { "id": "fe4", "start": "f5", "end": "f6" },
            { "id": "fe5", "start": "f6", "end": "f7" },
            { "id": "fe6", "start": "f7", "end": "f4" }
          ]
        },
        "color": { "r": 60, "g": 55, "b": 50, "a": 255 },
        "thickness": 5.0
      }
    ],
    "entities": [
      {
        "id": "entity-1",
        "name": "Alaric (Warrior)",
        "position": { "x": 250.0, "y": 200.0 },
        "radius": 18.0,
        "color": { "r": 30, "g": 144, "b": 255, "a": 255 }
      },
      {
        "id": "entity-2",
        "name": "GM (Surprise)",
        "position": { "x": 700.0, "y": 600.0 },
        "radius": 22.0,
        "color": { "r": 220, "g": 20, "b": 60, "a": 255 }
      }
    ]
  }
}
```

---

## 14. Versioning and migration strategy

```csharp
// Current format v1 — future versions add fields with backward compatibility
public abstract class MapFileFormat
{
    public int Version { get; protected set; }
    public abstract Map Read(JsonElement root);
    public abstract void Write(Map map, Utf8JsonWriter writer);
}

public sealed class MapFileFormatV1 : MapFileFormat { ... }   // Current

// Format registration:
//   v1  → MapFileFormatV1
//   v2  → MapFileFormatV2  (migrates from v1)
//   vN  → MapFileFormatVN  (migrates from vN-1)
```

`MapSerializer`:

1. Reads the `version` field of the file.
2. Applies progressive migrations `v1 → v2 → ... → vCurrent` (if necessary).
3. Returns a `Map` from the current domain model.

Rule: **never remove fields from an older format without a migration** — a `.json` map file from 3 versions ago must still open.

> **Note on wall format migration**: if an earlier format stored walls as a flat `points` array, the migration converts consecutive points to `WallGraph` nodes and edges (`p[i] → p[i+1]` becomes edge `e[i]`). For closed shapes (`isClosed`), a final edge from the last point back to the first is added.

---

## 15. Validations

| Rule | Behavior |
|---|---|
| Invalid `format` | Open error: "The file is not a Guildarf's tools map" |
| `version` higher than supported | Error with message "This file was created with a newer version" |
| Missing or lower `version` | Automatic migration |
| WallGraph with < 2 nodes | File considered corrupt; ignored or error depending on `strict` |
| Edge referencing a non-existent node ID | Rejected in validation |
| Duplicate node/edge IDs within a graph | Warning + regeneration of the duplicate ID |
| Room boundary not forming a single closed cycle | Rejected: "Room boundary must be a single closed cycle" |
| `NaN`/`Infinity` coordinates | Rejected in validation |

> The `GuildTools.Core` layer exposes `MapValidationService.Validate(Map)` which returns a list of warnings/errors, used both on load and on preventive save.
