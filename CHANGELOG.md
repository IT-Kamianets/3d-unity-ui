# Changelog

All notable changes to this package are documented in this file. Since 0.2.0 the entries are written by
[Changesets](https://github.com/changesets/changesets) when the release pull request is merged; do not edit
the new sections by hand. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) and
the package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

Fixes from the November 2026 code review:

- `FormatTime` rounds once and is culture-invariant (`1:00.0`, never `0:60.0`). `UiShapes.Circle` makes each sprite once. Edit-mode tests.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.1

- `UiShapes` and `LineDrawer`, moved here from Scribe and Master.

## 0.1.0

- First version.
