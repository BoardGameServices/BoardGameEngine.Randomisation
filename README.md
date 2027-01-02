# BoardGameEngine.Randomisation
A lightweight .NET library providing reusable randomisation functionality for board games.

## Overview

BoardGameEngine.Randomisation aims to provide a simple and consistent API
for common randomisation operations within board game applications.

The library is designed to be independent of any particular board game,
application architecture or hosting environment.

## Design principles

- Simple and intuitive public API.
- Minimal external dependencies.
- No game-specific knowledge.
- Comprehensive automated testing.
- Independent versioning and distribution through NuGet.

## Planned functionality

Initial development will focus on:

- Rolling a single six-sided die (1D6).
- Shuffling a collection without modifying the original collection.

Additional functionality will be introduced incrementally.

## Development

For prerequisites, local development instructions and pre-commit hook
configuration, see the [Development Setup Guide](docs/DevelopmentSetup.md).

Our [versioning and release strategy](docs/architecture/decisions/0001-versioning-and-release-strategy.md)
explains how squash commits determine the next package version.

## Project status

This project is in early development. A NuGet package is not yet available.
