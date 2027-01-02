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
| `build`, including `build(deps)` | None by itself |

Breaking changes take precedence regardless of type. Promotion to `1.0.0`
requires an explicit decision. A release without a qualifying change is
skipped. Validation still runs independently of the title.

The first dice feature yields `0.1.0`. A fix and a new shuffle feature after
`v0.1.0` together yield `0.2.0`. Documentation alone leaves the tag unchanged.

### Git history and release tags

The caller must provide the complete history of the revision being versioned
and all release tags on that history. A shallow checkout can hide both the
latest release and unreleased changes. Even a full checkout can omit tags.

The calculator is read-only. It must reject shallow repositories before
selecting a release baseline, explain how to obtain the missing history and
exit with a non-zero status without reporting a version. It never fetches
history or tags itself.

### Repository initialisation

Before the first release, exclude a root commit (a commit with no parents)
from version calculation only if its subject is exactly `Initial commit`.
This accommodates GitHub's default repository initialisation message without
rewriting history or creating a `v0.0.0` tag.

All other unreleased commits remain subject to Conventional Commit validation,
including a root commit titled `Initial Commit` or a later commit titled
`Initial commit`.

### Reviewing build and dependency changes

Before merging, the reviewer assesses the impact on package consumers,
including for automated dependency updates. Check the diff for changes to
direct and transitive dependencies. Amend the PR title if needed and preserve
the agreed title and any breaking change footer in the squash commit.
CI uses that commit to calculate the increment without a separate approval step.

- Use `build` for build tooling and `build(deps)` for dependency maintenance
  with no consumer impact, such as updating xUnit.
- Use `fix(deps)` for consumer-facing dependency fixes. Security fixes affecting
  direct or transitive runtime dependencies require a package release.
- Use `feat` for new consumer capabilities, such as supporting another target
  framework.
- Mark breaking changes explicitly, for example
  `build!: remove support for .NET 10`. The breaking change rule takes precedence.

## Release sequence

1. Determine the version and source revision before compiling release binaries.
2. Build in Release mode, test those binaries and pack without recompiling.
3. Install the candidate package in an isolated .NET consumer and exercise its API.
4. Publish that same package privately to GitHub Packages with narrowly scoped
   permissions. Verify consumption of the exact version from the registry.
5. Tag the verified source revision with `v<version>`, for example `v0.1.0`.

## Consequences

Release decisions depend on accurate squash messages and available Git history.
Serialise publication for this package. If publication succeeds but verification
or tagging fails, reconcile the existing package with the original build and
revision before retrying. Never replace a published version or move a release tag.

This decision applies to Randomisation. Other repositories can reuse the
principles while retaining their own release boundaries and version streams.
