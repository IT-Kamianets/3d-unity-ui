# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.3.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.2.0

None that games must act on beyond the dependency note: engine dependencies are now declared in `package.json`
(`com.itkamianets.3d-unity-input` 0.2.0, `com.unity.ugui` 2.6.0, `com.unity.inputsystem` 1.20.0).
`UiBuilder.FormatTime` now rounds once and is culture-invariant, so a time near a full minute shows `1:00.0`
instead of `0:60.0`.

## 0.1.1

`UiShapes` and `LineDrawer` moved here from Scribe and Master; nothing to migrate for games that did not copy them.

## 0.1.0

First release; nothing to migrate.
