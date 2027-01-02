# BoardGameEngine.Randomisation

This .NET 10 library supplies game-independent randomisation through NuGet.
Thunderbirds owns game rules, character eligibility and application security.
Keep the library free of hosting concerns and external runtime dependencies
unless a concrete consumer requirement justifies a change.

## Development

- Use short-lived branches from `main` and small squash-merged PRs. Write the
  PR title as a Conventional Commit describing the change to consumers.
- Keep library code in `src/` and its xUnit v3 unit tests in `tests/UnitTests/`.
- Keep delivery automation in `scripts/` and its unit and integration tests
  in `tests/Automation/`.
- Follow `.editorconfig`, centralise build policy in `Directory.Build.props`
  and dependency versions in `Directory.Packages.props`.
- Document public APIs, including bounds, mutation and ordering guarantees.
  Use controlled randomness for deterministic tests. Repeated rolls and
  unchanged shuffle order are valid outcomes.
- A published feature is complete when an independent consumer can install
  the package and exercise the behaviour in the story.

## Verification

Run from the repository root. The pre-commit hook checks the staged snapshot.
These commands check the working directory.

```sh
dotnet restore
dotnet format --verify-no-changes --no-restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

See [Development setup](docs/DevelopmentSetup.md) for the hook and
[ADR 0001](docs/architecture/decisions/0001-versioning-and-release-strategy.md)
for the agreed release policy. Check the current workflows before assuming
that a release step is automated.
