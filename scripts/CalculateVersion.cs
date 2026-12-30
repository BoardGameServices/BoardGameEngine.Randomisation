#!/usr/bin/env dotnet
#:property GenerateDocumentationFile=true
#:package NuGet.Versioning
#:include VersionRules.cs
#:include GitHistory.cs

using BoardGameEngine.Automation;

var repositoryPath = Directory.GetCurrentDirectory();

var currentVersion = await GitHistory.GetCurrentVersionAsync(repositoryPath);

var commits = await GitHistory.GetUnreleasedCommitsAsync(repositoryPath);

var increment = VersionRules.DetermineHighestIncrement(commits);

var nextVersion = VersionRules.CalculateNextVersion(
    currentVersion,
    increment);

Console.WriteLine($"Current version: {currentVersion}");
Console.WriteLine($"Unreleased commits: {commits.Count}");
Console.WriteLine($"Version increment: {increment}");
Console.WriteLine($"Next version: {nextVersion}");