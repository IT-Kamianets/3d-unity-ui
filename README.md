# 3d-unity-ui

Small helpers for building a game's screens in code with plain uGUI, on the IT Kamianets 3D Engine.

### Logic

`UiBuilder` makes the pieces every HUD needs, placed by anchors (0 to 1 of the parent) so a layout looks the same at any resolution:

- `CreateCanvas`: a full-screen overlay canvas that scales with the screen (1920 by 1080 reference).
- `Box`, `Label`, `Bar` (with `SetFill`) and `Button`: rectangles, text, a bar that shows a fraction, a button.
- `EnsureEventSystem`: an event system whose pointer, submit and cancel actions come from `3d-unity-input`'s `EngineInput`, so buttons answer to mouse, keyboard and gamepad without a project-wide input asset.
- `SetText` (only writes when the text changed), `Select` (highlights a screen's first button) and `FormatTime`.

`UiShapes` (a runtime circle sprite, `ScreenRect`, `Quit`) and `LineDrawer` (a polyline from pooled rectangles on a panel, for tracing screens).

The game decides what its screens say and when they show. This package has no styling system, no layout groups and no game screens.

### Status

v0.1.1: `UiBuilder`, `UiShapes`, `LineDrawer`. Used by every Temnorid game with screens built in code (Arena, Caravan Guard, Conquest, Craft, Detective, Dungeons, Escape, Hippodrome, Legends and Master).

### Roadmap

- TextMeshPro text as an option.
- A small tween for screens that fade in.
