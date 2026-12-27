# Changelog

All notable changes to this package are documented in this file. Since 0.2.0 the entries are written by
[Changesets](https://github.com/changesets/changesets) when the release pull request is merged; do not edit
the new sections by hand. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) and
the package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.3.0

### Minor Changes

- [#2](https://github.com/IT-Kamianets/3d-unity-ui/pull/2) [`253dbaa`](https://github.com/IT-Kamianets/3d-unity-ui/commit/253dbaa4e57cc911b4f13ba6def7b35731441745) Thanks [@DmytroHoncharUA](https://github.com/DmytroHoncharUA)! - Needs Unity 6000.7 or newer (was 6000.6). The API did not change.

## 0.2.0

Fixes from the November 2026 code review:

- `FormatTime` rounds once and is culture-invariant (`1:00.0`, never `0:60.0`). `UiShapes.Circle` makes each sprite once. Edit-mode tests.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.1

- `UiShapes` and `LineDrawer`, moved here from Scribe and Master.

## 0.1.0

- First version.
