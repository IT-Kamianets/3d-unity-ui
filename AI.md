# AI.md: 3d-unity-ui (for coding agents)

`com.itkamianets.3d-unity-ui` has small helpers for building a game's screens in code with plain uGUI, for games on the IT-Kamianets 3D
Engine: panels, labels, bars, buttons and an event system wired to `3d-unity-input`. No styling system, no layouts
beyond anchors, no game screens. It depends on `3d-unity-input` (`com.itkamianets.3d-unity-input`),
`com.unity.ugui` and `com.unity.inputsystem` (declared in `package.json`). Namespace and assembly
`ITKamianets.Engine.UI` (Runtime); edit-mode tests in `ITKamianets.Engine.UI.Tests`. Unity 6000.6. Version in
`package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/UiBuilder.cs` | `sealed class UiBuilder` (instance members use its `Font`, `ButtonColour`, `ButtonHighlight`, `ButtonSelected`, `ButtonPressed`, `ButtonFontSize`). Static: `CreateCanvas(Transform parent, string name = "HudCanvas")` (overlay canvas, 1920 by 1080 reference), `EnsureEventSystem(Transform parent)`, `Box(name, parent, min, max, colour)`, `Bar(name, parent, min, max, colour)` returning the fill `Image`, `SetFill(Image fill, float fraction)`, `SetText(Text label, string value)`, `Select(GameObject screen)`, `FormatTime(float seconds)` (`1:05.3`). Instance: `Label(name, parent, text, size, TextAnchor, min, max, colour, wrap = false)`, `Button(text, parent, min, max, Action onClick)`. Everything is placed by anchors (0 to 1 of the parent). |
| `Runtime/UiShapes.cs` | static `UiShapes`: `Circle(bool filled)` (128 px sprite made once and shared), `ScreenRect(RectTransform)` (pixels, for an overlay canvas), `Quit()` (stops play mode in the editor). `sealed class LineDrawer(RectTransform panel, Color colour, float thickness, Sprite dot)`: `Set(IList<Vector2> points)` (panel units 0 to 1, y up), `Clear()`. |
| `Runtime/ITKamianets.Engine.UI.asmdef` | The Runtime assembly; references `ITKamianets.Engine.Input`, `Unity.InputSystem`, `UnityEngine.UI`. |
| `Tests/Editor/UiTests.cs` | Edit-mode tests: `FormatTime` rounding and culture, the circle sprite made once. |

## Usage rules

- Build a screen once, keep the references, and update it with `SetText` and `SetFill`; do not rebuild it every frame.
- Place by anchors, never by pixel offsets, so a layout looks the same at any resolution.
- Call `EnsureEventSystem` once so mouse, keyboard and gamepad reach the buttons through `EngineInput`: it adds an
  `InputSystemUIInputModule` wired to the engine actions, so no project-wide actions asset is needed.
- Set `Font` and the `Button*` colours on the `UiBuilder` instance before building buttons and labels.
- The game decides what its screens say and when they show. Do not add styling systems, layout groups or game
  screens here.

## Traps

- `UiBuilder` uses the legacy `UnityEngine.UI.Text` (a `Font`), not TextMeshPro (still on the roadmap).
- `Label` and `Button` are instance methods (they use `Font` and the button colours); `Box`, `Bar`, `SetFill`,
  `SetText`, `Select`, `CreateCanvas` and `EnsureEventSystem` are static.
- `FormatTime` rounds once and ignores the culture (`1:00.0`, never `0:60.0`); keep it that way.
- `UiShapes.Circle` returns the same sprite every time: do not destroy it, and tint it with the `Image` colour.
- `Select(screen)` highlights the screen's first button so the keyboard or a gamepad can use it at once, and does
  nothing without an `EventSystem`. `EnsureEventSystem` keeps an `EventSystem` that already exists and does not rewire it.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
