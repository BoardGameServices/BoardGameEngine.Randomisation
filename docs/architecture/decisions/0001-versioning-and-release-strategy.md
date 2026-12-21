# ADR 0001 — Versioning and releasing the Randomisation package

**Status** — Accepted. Version calculation and publishing are pending implementation.

## Context

We squash small PRs into `main` and distribute one package independently of
Thunderbirds. Several merges may contribute to one release. We want to trace
each published package to a tested revision without maintaining version-bump
commits or a dependency graph for multiple packages.

## Decision

Use Conventional Commit PR titles and preserve them as squash commit subjects.
For example, `feat(dice): introduce a single six-sided die` describes a feature
and `fix: correct die bounds` describes a fix. Scopes are optional.

On successful integration into `main`, consider every unreleased commit since
the latest successful release tag on that history. Before the first tag, use
`0.0.0` as the baseline. Apply the highest applicable increment once.

| Change | Increment |
| --- | --- |
| Breaking change marked by `!` before the colon or a `BREAKING CHANGE:` footer | Minor during 0.x, major from 1.0.0 |
| `feat` | Minor |
| `fix`, `perf` | Patch |
| `docs`, `test`, `style`, `refactor`, `ci`, `chore` | None by themselves |
| `build` | Explicit review of release impact |

Breaking changes take precedence regardless of type. Promotion to `1.0.0`
requires an explicit decision. A release without a qualifying change is
skipped. Validation still runs independently of the title.

The first dice feature yields `0.1.0`. A fix and a new shuffle feature after
`v0.1.0` together yield `0.2.0`. Documentation alone leaves the tag unchanged.

## Release sequence

1. Determine the version and source revision before compiling release binaries.
2. Build in Release mode, test those binaries and pack without recompiling.
3. Install the candidate package in an isolated .NET consumer and exercise its API.
4. Publish that same package privately to GitHub Packages with narrowly scoped
   permissions. Verify consumption of the exact version from the registry.
5. Tag the verified source revision with `v<version>`, for example `v0.1.0`.

## Consequences

Release decisions depend on accurate squash messages and available Git history.
Review the title against the diff and preserve any breaking change marker.
Serialise publication for this package. If publication succeeds but verification
or tagging fails, reconcile the existing package with the original build and
revision before retrying. Never replace a published version or move a release tag.

This decision applies to Randomisation. Other repositories can reuse the
principles while retaining their own release boundaries and version streams.
