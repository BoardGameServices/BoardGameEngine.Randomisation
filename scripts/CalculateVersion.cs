#!/usr/bin/env dotnet
#:property GenerateDocumentationFile=true
#:package NuGet.Versioning
#:include VersionRules.cs
#:include GitHistory.cs

using BoardGameEngine.Automation;

var repositoryPath = Directory.GetCurrentDirectory();

var context = await GitHistory.GetReleaseContextAsync(repositoryPath);

var increment = VersionRules.DetermineHighestIncrement(
    context.UnreleasedCommits);

var nextVersion = VersionRules.CalculateNextVersion(
    context.CurrentVersion,
    increment);

Console.WriteLine($"Current version: {context.CurrentVersion}");
Console.WriteLine($"Revision: {context.Revision}");
Console.WriteLine($"Unreleased commits: {context.UnreleasedCommits.Count}");
Console.WriteLine($"Version increment: {increment}");
Console.WriteLine($"Next version: {nextVersion}");