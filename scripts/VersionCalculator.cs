namespace BoardGameEngine.Automation
{
    internal static class VersionCalculator
    {
        internal static async Task<int> RunAsync(
            string repositoryPath,
            TextWriter output,
            TextWriter error)
        {
            try
            {
                var context = await GitHistory.GetReleaseContextAsync(repositoryPath);

                var increment = VersionRules.DetermineHighestIncrement(
                    context.UnreleasedCommits);

                var nextVersion = VersionRules.CalculateNextVersion(
                    context.CurrentVersion,
                    increment);

                output.WriteLine($"Current version: {context.CurrentVersion}");
                output.WriteLine($"Revision: {context.Revision}");
                output.WriteLine($"Unreleased commits: {context.UnreleasedCommits.Count}");
                output.WriteLine($"Version increment: {increment}");
                output.WriteLine($"Next version: {nextVersion}");

                return 0;
            }
            catch (Exception exception) when (
                exception is ArgumentException
                    or FormatException
                    or GitCommandException)
            {
                error.WriteLine(exception.Message);

                return 1;
            }
        }
    }
}
