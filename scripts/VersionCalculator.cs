using System.Text.Json;
using System.Text.Json.Serialization;

namespace BoardGameEngine.Automation
{
    internal static class VersionCalculator
    {
        internal static async Task<int> RunAsync(
            string repositoryPath,
            TextWriter output,
            TextWriter error,
            params string[] args)
        {
            try
            {
                var json = args switch
                {
                    [] => false,
                    ["--json"] => true,
                    _ => throw new ArgumentException(
                        "Unsupported arguments.", nameof(args))
                };

                var context = await GitHistory.GetReleaseContextAsync(repositoryPath);

                var increment = VersionRules.DetermineHighestIncrement(
                    context.UnreleasedCommits);

                var nextVersion = VersionRules.CalculateNextVersion(
                    context.CurrentVersion,
                    increment);

                var result = new VersionCalculationResult(
                    CurrentVersion: context.CurrentVersion.ToString(),
                    NextVersion: nextVersion.ToString(),
                    Increment: increment.ToString(),
                    ReleaseRequired: increment != VersionIncrement.None,
                    Revision: context.Revision,
                    UnreleasedCommitCount: context.UnreleasedCommits.Count);

                if (json)
                {
                    output.WriteLine(JsonSerializer.Serialize(
                        result,
                        VersionCalculatorJsonContext.Default.VersionCalculationResult));
                }
                else
                {
                    WriteHumanReadableOutput(result, output);
                }

                return 0;
            }
            catch (Exception exception) when (
                exception is ArgumentException
                    or FormatException
                    or GitCommandException
                    or ShallowRepositoryException)
            {
                error.WriteLine(exception.Message);

                return 1;
            }
        }

        private static void WriteHumanReadableOutput(
            VersionCalculationResult result,
            TextWriter output)
        {
            output.WriteLine($"Current version: {result.CurrentVersion}");
            output.WriteLine($"Revision: {result.Revision}");
            output.WriteLine($"Unreleased commits: {result.UnreleasedCommitCount}");
            output.WriteLine($"Release required: {result.ReleaseRequired}");
            output.WriteLine($"Version increment: {result.Increment}");
            output.WriteLine($"Next version: {result.NextVersion}");
        }
    }

    internal sealed record VersionCalculationResult(
        string CurrentVersion,
        string NextVersion,
        string Increment,
        bool ReleaseRequired,
        string Revision,
        int UnreleasedCommitCount);

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        WriteIndented = false)]
    [JsonSerializable(typeof(VersionCalculationResult))]
    internal sealed partial class VersionCalculatorJsonContext : JsonSerializerContext
    {
    }
}
