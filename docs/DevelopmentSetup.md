# Development Setup

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Git](https://git-scm.com/)

The required .NET SDK version and roll-forward policy are defined in
[`global.json`](../global.json).

## Getting started

Clone the repository and run the following commands from the repository root.

### Restore dependencies

```shell
dotnet restore
```

### Build the solution

```shell
dotnet build --configuration Release
```

### Run unit tests

```shell
dotnet test --configuration Release
```

Unit tests use xUnit v3 with Microsoft.Testing.Platform.

## Pre-commit hooks

The repository includes version-controlled Git hooks to provide local
quality checks before committing changes.

### Installation

Configure Git to use the repository's hooks directory:

```shell
git config --local core.hooksPath .githooks
```

This is a one-time setup step for each clone.

### Verification

Confirm the hooks directory is configured correctly:

```shell
git config --get core.hooksPath
```

Expected output:

```text
.githooks
```

To execute the pre-commit hook manually:

```shell
git hook run pre-commit
```

### Quality checks

The hook copies the staged files into a temporary directory and runs the
following checks there. Unstaged edits and untracked files are excluded.

1. Restore dependencies.
2. Verify code formatting.
3. Build the solution in Release configuration with static analysis enabled.
4. Run unit tests.

If any check fails, the commit is blocked until the issue is resolved.

Quality checks are skipped when all staged changes are Markdown files.
With nothing staged, a manual hook run checks the current index. To check
unstaged edits, run the .NET commands directly in your working directory.

### Resolving formatting issues

To automatically correct formatting issues, run:

```shell
dotnet format
```

Run this in your working directory. Review and stage any resulting changes
before retrying the commit. If the fix is already present locally, check
`git diff --staged` to confirm that the correction is staged.
