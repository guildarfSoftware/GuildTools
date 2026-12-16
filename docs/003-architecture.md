# 003 — Technical Architecture

## 1. Architectural principles

| Principle | Description |
|---|---|
| **Layer separation** | Engine ≠ Model ≠ Rendering ≠ UI. Each layer is an independent .NET project |
| **Directed dependencies** | Higher-level layers depend on lower-level layers, never the reverse |
| **UI-free core** | `GuildTools.Core` does not reference Avalonia or Skia; it is pure domain logic |
| **Isolated rendering** | `GuildTools.Rendering` depends on Skia but NOT on Avalonia (rendering can evolve or be reused) |
| **MVVM in the UI** | `GuildTools.App` uses MVVM and only communicates with the rest via ViewModels |
| **Plugin-ready** | Contracts (interfaces) defined from the start for future modules (workspace, turns, Obsidian...) |

---

## 2. Layer diagram

```
┌────────────────────────────────────────────────────────────────────┐
│                     GuildTools.App (Avalonia UI)                  │
│  · Windows / Dialogs / Menus · i18n · Service orchestration       │
│  · MVVM ViewModels · Bindings to the editor                       │
└───────────────────────────────┬────────────────────────────────────┘
                                │
┌───────────────────────────────▼────────────────────────────────────┐
│                     GuildTools.Editor                              │
│  · Tools (Select, Draw Room, Free Wall)                            │
│  · Tool state machine · Interaction (input)                        │
│  · Commands (undo/redo) · Selection transformations                │
└───────────────────────────────┬────────────────────────────────────┘
                                │
┌───────────────────────────────▼────────────────────────────────────┐
│                     GuildTools.Rendering (SkiaSharp)              │
│  · IRenderer · Camera (zoom/pan) · Culling · Grid drawing          │
│  · Room, free wall, entity, overlay rendering                      │
│  · PNG export                                                      │
└───────────────────────────────┬────────────────────────────────────┘
                                │
┌───────────────────────────────▼────────────────────────────────────┐
│                       GuildTools.Core (domain)                    │
│  · Data model (Map, Room, FreeWall, Entity, Layer, Grid)           │
│  · Domain services (geometry, snapping, validation)                │
│  · Persistence (JSON) · Versioned serialization                    │
└────────────────────────────────────────────────────────────────────┘
```

---

## 3. Solution structure

```
GuildTools.sln
├── src/
│   ├── GuildTools.Core/              # Domain + persistence (no UI)
│   │   ├── Model/
│   │   │   ├── Map.cs
│   │   │   ├── Room.cs
│   │   │   ├── FreeWall.cs
│   │   │   ├── WallGraph.cs
│   │   │   ├── WallNode.cs
│   │   │   ├── WallEdge.cs
│   │   │   ├── Entity.cs
│   │   │   ├── MapLayer.cs
│   │   │   ├── GridSettings.cs
│   │   │   └── CameraState.cs
│   │   ├── Services/
│   │   │   ├── ISnappingService.cs
│   │   │   ├── GeometryService.cs
│   │   │   ├── WallGraphService.cs
│   │   │   └── MapValidationService.cs
│   │   ├── Persistence/
│   │   │   ├── MapFileService.cs
│   │   │   ├── MapFileFormat.cs
│   │   │   └── MapSerializer.cs
│   │   └── (contracts for future modules)
│   │       └── Modules/
│   │           ├── IModuleContract.cs
│   │           ├── IMapEditorService.cs
│   │           └── IWorkspaceHost.cs   # Future
│   ├── GuildTools.Rendering/
│   │   ├── Renderers/
│   │   │   ├── MapRenderer.cs
│   │   │   ├── GridRenderer.cs
│   │   │   ├── RoomRenderer.cs
│   │   │   ├── FreeWallRenderer.cs
│   │   │   └── EntityRenderer.cs
│   │   ├── Camera.cs
│   │   ├── Viewport.cs
│   │   ├── CullingService.cs
│   │   └── PngExporter.cs
│   ├── GuildTools.Editor/
│   │   ├── Tools/
│   │   │   ├── ITool.cs
│   │   │   ├── ToolManager.cs
│   │   │   ├── SelectMoveTool.cs
│   │   │   ├── DrawRoomTool.cs
│   │   │   ├── FreeWallTool.cs
│   │   │   └── EraserTool.cs
│   │   ├── EditorSession.cs
│   │   ├── SelectionService.cs
│   │   └── Commands/
│   │       ├── ICommand.cs
│   │       └── CommandHistory.cs   # undo/redo
│   ├── GuildTools.Workspace/         # [FUTURE] Infinite canvas + windows
│   │   ├── Canvas.cs
│   │   ├── WorkspaceWindow.cs
│   │   └── WorkspaceManager.cs
│   ├── GuildTools.Plugins/           # [FUTURE] Module contracts
│   │   ├── IModule.cs
│   │   ├── IModuleHost.cs
│   │   └── ModuleRegistry.cs
│   └── GuildTools.App/
│       ├── App.axaml / App.axaml.cs
│       ├── MainWindow.axaml
│       ├── ViewModels/
│       │   ├── MainWindowViewModel.cs
│       │   ├── MapEditorViewModel.cs
│       │   └── PropertiesPanelViewModel.cs
│       ├── Views/
│       │   ├── MainWindow.axaml
│       │   ├── CanvasHost.axaml
│       │   └── LayersPanel.axaml
│       ├── Localization/
│       │   ├── en.resjson
│       │   └── es.resjson
│       └── Services/
│           └── DialogService.cs
└── tests/
    ├── GuildTools.Core.Tests/
    ├── GuildTools.Rendering.Tests/
    └── GuildTools.Editor.Tests/
```

---

## 4. Domain model (Core)

### 4.1. Main entities

```csharp
// Map data model
public sealed class Map
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Version { get; set; } = 1;
    public GridSettings Grid { get; set; }
    public CameraState Camera { get; set; }
    public List<Layer> Layers { get; set; }
    public List<Room> Rooms { get; set; }
    public List<FreeWall> FreeWalls { get; set; }
    public List<Entity> Entities { get; set; }
}

// Wall graph primitives — walls are graphs, not flat point lists.
// This enables edge subdivision (grab a virtual point on an edge to
// create a new node), branching (T-junctions), and node-level editing.
public sealed class WallNode
{
    public string Id { get; set; }
    public Point Position { get; set; }       // World space
}

public sealed class WallEdge
{
    public string Id { get; set; }
    public string StartNodeId { get; set; }   // Undirected in the model
    public string EndNodeId { get; set; }
}

public sealed class WallGraph
{
    public List<WallNode> Nodes { get; set; }
    public List<WallEdge> Edges { get; set; }
}

public sealed class Room
{
    public string Id { get; set; }
    public string Name { get; set; }
    public WallGraph Boundary { get; set; }   // Closed cycle — any polygon shape
    public Color FillColor { get; set; }
    public Color WallColor { get; set; }
    public double WallThickness { get; set; }
    public bool IsSelected { get; set; }
}

public sealed class FreeWall
{
    public string Id { get; set; }
    public WallGraph Graph { get; set; }      // Open path, tree, or closed loop
    public Color Color { get; set; }
    public double Thickness { get; set; }
}

public sealed class Entity
{
    public string Id { get; set; }
    public string Name { get; set; }
    public Point Position { get; set; }       // Center
    public double Radius { get; set; }
    public Color Color { get; set; }
}

public sealed class Layer
{
    public LayerType Type { get; set; }       // Background, Rooms, FreeWalls, Entities, Overlays
    public bool IsVisible { get; set; } = true;
    public bool IsLocked { get; set; }
    public bool IsSelected { get; set; }
    // Future: Name, Grouping, ZOrder ...
}

public sealed class GridSettings
{
    public bool IsEnabled { get; set; }
    public bool SnappingEnabled { get; set; }
    public double CellSizeFeet { get; set; } = 5;      // D&D standard
    public double PixelsPerFoot { get; set; } = 20;     // World resolution
}
```

### 4.2. Key enums

```csharp
public enum LayerType
{
    Background,
    Rooms,
    FreeWalls,
    Entities,
    Overlays
}

public enum ToolType
{
    SelectMove,
    DrawRoom,
    FreeWall,
    Eraser
}
```

---

## 5. Tool system (Editor)

### 5.1. Tool contract

```csharp
public interface ITool
{
    ToolType Type { get; }
    void MouseDown(EditorContext ctx, Point worldPos);
    void MouseMove(EditorContext ctx, Point worldPos);
    void MouseUp(EditorContext ctx, Point worldPos);
    void KeyDown(EditorContext ctx, Key key);
    void KeyUp(EditorContext ctx, Key key);
    void Cancel(EditorContext ctx);            // Esc mid-operation
    void Render(IOverlayCanvas canvas);        // Temporary tool overlays
}
```

### 5.2. `EditorContext`

Shared context that tools receive on each input event: contains the map, selection, snapping service, camera, and command history. This keeps tools decoupled from any concrete UI.

### 5.3. State machine

Each tool implements a micro state machine (e.g., `DrawRoomTool`):

```
Idle ──MouseDown──► Drawing ──MouseMove──► Previewing
  ▲                   │                        │
  └──────Cancel───────┴────────MouseUp─────────┘
                       │
                       ▼
                   Commit (create Room)
```

- `Idle`: waiting for the first click.
- `Drawing`: dragging (preview).
- `Previewing`: active visual feedback.
- `Commit`: room added to the map and registered in the command history.

### 5.4. Selection

`SelectionService` maintains a set of selected IDs. Selection is per layer (rooms, or walls, or entities — no mixing in the MVP, except marquee mode which filters by type).

### 5.5. Commands (undo/redo)

**Command** pattern with history:

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
    string Description { get; }
}

public sealed class MoveRoomCommand : ICommand { ... }
public sealed class AddRoomCommand : ICommand { ... }
public sealed class ResizeRoomCommand : ICommand { ... }
public sealed class MoveNodeCommand : ICommand { ... }           // graph node move
public sealed class AddNodeCommand : ICommand { ... }            // insert node on edge
public sealed class SubdivideEdgeCommand : ICommand { ... }      // split edge into two
public sealed class RemoveNodeCommand : ICommand { ... }         // delete a graph node
```

`CommandHistory` maintains two stacks (undo/redo) with a configurable limit. Every editing operation is wrapped in a command, enabling uniform undo/redo (FR-54).

### 5.6. WallGraphService (edge subdivision)

`WallGraphService` in `GuildTools.Core` provides all graph operations on `WallGraph`:

```csharp
public sealed class WallGraphService
{
    // Returns the edge closest to the given world position within a threshold.
    WallEdge? HitTestEdge(WallGraph graph, Point worldPos, double thresholdPx);

    // Returns the node closest to the given world position within a threshold.
    WallNode? HitTestNode(WallGraph graph, Point worldPos, double thresholdPx);

    // Subdivides the target edge at position, creating a new node that splits
    // the edge into two edges joined at the new node.
    //
    // Before:  n1 ──── e1 ──── n2
    // After:   n1 ── e1 ── n3 ── e2 ── n2
    WallNode SubdivideEdge(WallGraph graph, string edgeId, Point position);

    // Adds a node to the graph and connects it to an existing node (branching).
    WallNode AddNodeConnectedTo(WallGraph graph, string targetNodeId, Point position);

    // Removes a node and repairs edges (reconnection, or edge removal for degree-2).
    void RemoveNode(WallGraph graph, string nodeId);
}
```

**Edge subdivision UX** (core interaction):
1. User hovers the `SelectMoveTool` over a wall/room boundary edge (not on an existing node).
2. A **virtual node handle** appears at the nearest point on the edge (midpoint or cursor projection).
3. User clicks and drags — `SubdivideEdgeCommand` creates the new node, and the drag continues as a `MoveNodeCommand` on that node.
4. The edge `e (n1→n2)` becomes two edges `e1 (n1→n3)` and `e2 (n3→n2)` at the new angle.

This is available for **both** room boundaries and free walls, since both use `WallGraph`.

---

## 6. Rendering (Rendering)

### 6.1. Render loop

`MapRenderer` composes the scene in this order (z-order):

```
1. Background
2. Grid (if visible)
3. Rooms (Rooms layer)
4. FreeWalls (Free Walls layer)
5. Entities (Entities layer)
6. Selection overlays (handles, highlight)
7. Tool overlays (draw previews)
8. Measurement overlays (future)
```

### 6.2. Camera and viewport

```csharp
public sealed class Camera
{
    public Vector2 Position { get; set; }   // World center
    public double Zoom { get; set; } = 1.0;
    public double MinZoom { get; } = 0.1;
    public double MaxZoom { get; } = 8.0;

    public Matrix GetTransform() => Matrix.Identity
        .Scale(Zoom, Zoom)
        .Translate(-Position);
}
```

Cursor-centered zoom:

```
worldPosBefore = ScreenToWorld(cursor)
apply zoom
worldPosAfter  = ScreenToWorld(cursor)
camera.Position += (worldPosBefore - worldPosAfter)
```

### 6.3. Culling

`CullingService` computes the visible world rectangle (`viewport.ToWorldRect()`) and discards out-of-bounds items before drawing. A spatial index (`RectTree`/quadtree) is planned for very large maps (future).

### 6.4. PNG export

`PngExporter` creates an `SKBitmap` at a target resolution (given in pixels per foot) and renders the whole map up to its bounds (`Map.Bounds`). Options:
- Output resolution (width/height or px/foot).
- Export area (full map vs current view).

---

## 7. Persistence (JSON)

### 7.1. Versioned format

The map is saved as a **standard `.json` file** (no custom extension). The format is identified by a `format` field:

```json
{
  "format": "guild-tools-map",
  "version": 1,
  "map": { ... }
}
```

Each format version is a registered `MapFileFormat`. `MapSerializer` picks the reader by `version` and applies progressive migrations (`v1 → v2 → v3...`). This guarantees backward compatibility (FR-62).

### 7.2. File service

```csharp
public interface IMapFileService
{
    Task<Map> LoadAsync(string path);
    Task SaveAsync(Map map, string path);
    Task<string> ExportPngAsync(Map map, MapExportOptions options);
    Task<Map> NewMapAsync(MapCreateOptions options);
}
```

### 7.3. Cultural invariant

All serialization uses `CultureInfo.InvariantCulture` for numbers. The map `.json` file is portable across systems (NFR-09, C5).

---

## 8. Future readiness (Workspace / Plugins)

Although the MVP does not implement the infinite canvas, **the architecture already defines the contracts**.

### 8.1. Module contracts (GuildTools.Plugins)

```csharp
public interface IModule
{
    string ModuleId { get; }
    string DisplayName { get; }
    IViewModel CreateViewModel();       // Module view
    void OnActivated();                  // When opened/activated in the workspace
    void OnDeactivated();
}
```

### 8.2. Workspace host (GuildTools.Workspace)

```csharp
public interface IWorkspaceHost
{
    void OpenModule(IModule module);
    void CloseModule(string moduleId);
    void SaveLayout(string presetName);   // Scene presets
    void LoadLayout(string presetName);
}
```

In the future, `MapEditorViewModel` in `GuildTools.App` will adapt to `IModule` without changes to Core/Rendering/Editor.

### 8.3. Inter-module communication

```csharp
public interface IEventBus
{
    void Publish<TEvent>(TEvent evt) where TEvent : IDomainEvent;
    IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IDomainEvent;
}
```

This bus lets future modules (turns, inventory, Obsidian) communicate without coupling directly to each other.

---

## 9. Patterns and conventions

| Area | Pattern/Convention |
|---|---|
| UI | MVVM with `CommunityToolkit.Mvvm` (source generators) |
| Commands | Classic `ICommand` for editing actions |
| Persistence | `Repository`/`Service` + version migration strategy |
| Rendering | Layered composition + culling |
| Extensibility | Contracts/interfaces + central registries (`ToolManager`, future `ModuleRegistry`) |
| DI | Lightweight DI (Microsoft.Extensions.DependencyInjection) in `GuildTools.App` |
| Tests | xUnit + FakeItEasy (mocking) for Core/Editor/Rendering |
| Naming | PascalCase, `GuildTools.*` namespaces, one class per file |
| Documentation | XML comments on public contracts |

---

## 10. Justified technical decisions

| Decision | Rejected alternative | Rationale |
|---|---|---|
| **Avalonia UI** | WPF / WinUI / MAUI | Real cross-platform (Win/Linux/macOS), SkiaSharp, idiomatic MVVM, active community |
| **SkiaSharp** | WPF `DrawingVisual`, `WriteableBitmap` | Full 2D rendering control, GPU acceleration, high-quality PNG export, platform-independent |
| **System.Text.Json** (JSON) | BinaryFormatter, XML, protobuf | Open format, inspectable, versionable, native `JsonSerializer` in modern .NET, polymorphism via discriminators |
| **Standard `.json` file** | Custom map extension (e.g., `.guildtools-map`) | No justification for a custom extension; standard `.json` is universally recognized, editable, and tool-friendly |
| **Separate layer projects** | Single-project monolith | Testability, separation of responsibilities, engine reuse without the UI |
| **CommunityToolkit.Mvvm** | Prism, ReactiveUI | Lightweight, source-generated, de facto standard in Avalonia |
| **xUnit + FakeItEasy** | NUnit, Moq | Mature, fast, clean syntax, good integration with modern .NET |

---

## 11. Performance (targets)

| Metric | Target |
|---|---|
| Canvas FPS | Constant 60 FPS with ≤ 1000 visible objects |
| Interaction latency | < 16 ms (fluid interaction during drag/zoom) |
| Large map load | < 1 s for 10,000 objects |
| Save | < 100 ms for typical maps (< 5,000 objects) |
| Memory | < 500 MB on typical maps; < 1 GB on very large maps |
| PNG export | Full-resolution export in < 5 s |

> (V) Verifiable in the MVP milestone.