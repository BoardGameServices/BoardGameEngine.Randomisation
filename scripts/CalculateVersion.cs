#!/usr/bin/env dotnet
#:property GenerateDocumentationFile=true
#:package NuGet.Versioning
#:include VersionRules.cs
#:include GitHistory.cs
#:include VersionCalculator.cs
#:include GitCommandException.cs

using BoardGameEngine.Automation;

return await VersionCalculator.RunAsync(
    Directory.GetCurrentDirectory(),
    Console.Out,
    Console.Error,
    args);