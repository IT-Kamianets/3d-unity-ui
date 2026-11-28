# Changelog

## 0.2.0

Fixes from the November 2026 code review:

- `FormatTime` rounds once and is culture-invariant (`1:00.0`, never `0:60.0`). `UiShapes.Circle` makes each sprite once. Edit-mode tests.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.0

- First version.

## 0.1.1

- `UiShapes` and `LineDrawer`, moved here from Scribe and Master.
