using System.Diagnostics;
using NuGet.Versioning;

namespace BoardGameEngine.Automation
{
    internal sealed class GitHistory
    {
        private static readonly NuGetVersion InitialVersion = new(0, 0, 0);

        internal static async Task<ReleaseContext> GetReleaseContextAsync(string path)
        {
            await EnsureFullHistoryAsync(path);

            var revision = await GetCurrentRevisionAsync(path);

            if (string.IsNullOrEmpty(revision))
            {
                return new ReleaseContext(InitialVersion, string.Empty, []);
            }

            var releaseTag = await GetLatestReleaseTagAsync(path, revision);

            var commits = await GetUnreleasedCommitsAsync(
                path,
                releaseTag,
                revision);

            return new ReleaseContext(
                releaseTag?.Version ?? InitialVersion,
                revision,
                commits);
        }

        private static async Task<string> RunGitAsync(string path, params string[] arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "git",
                WorkingDirectory = path,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            foreach (var argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            foreach (var key in startInfo.Environment.Keys
                .Where(key => key.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase))
                .ToArray())
            {
                startInfo.Environment.Remove(key);
            }

            using var process = Process.Start(startInfo)
                ?? throw new InvalidOperationException(
                    "Failed to start Git.");

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new GitCommandException(
                    process.ExitCode,
                    $"Git command failed: {error}");
            }

            return output;
        }

        private static ReleaseTag ParseReleaseTag(string tag)
        {
            if (!NuGetVersion.TryParseStrict(tag[1..], out var version))
            {
                throw new FormatException(
                    $"Release tag '{tag}' is not a valid semantic version.");
            }

            return new ReleaseTag(tag, version);
        }

        private static bool IsRepositoryInitialisationCommit(
            string parents,
            string subject)
        {
            return string.IsNullOrEmpty(parents) &&
                subject == "Initial commit";
        }

        private static async Task<string> GetCurrentRevisionAsync(string path)
        {
            var revision = await RunGitAsync(
                path,
                "rev-parse",
                "--revs-only",
                "HEAD");

            return revision.Trim();
        }

        private static async Task<ReleaseTag?> GetLatestReleaseTagAsync(
            string path,
            string revision)
        {
            var output = await RunGitAsync(
                path,
                "tag",
                $"--merged={revision}",
                "--list",
                "v[0-9]*");

            var tags = output.ReplaceLineEndings("\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries);

            return tags
                .Select(ParseReleaseTag)
                .Where(tag => !tag.Version.IsPrerelease)
                .MaxBy(tag => tag.Version);
        }

        private static async Task<IReadOnlyList<string>> GetUnreleasedCommitsAsync(
            string path,
            ReleaseTag? releaseTag,
            string revision)
        {
            var revisionRange = releaseTag is null
                ? revision
                : $"{releaseTag.Name}..{revision}";

            var output = await RunGitAsync(
                path,
                "log",
                "--format=%P%n%s%n%B",
                "-z",
                revisionRange);

            var commits = new List<string>();

            foreach (var commit in output.Split('\0', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = commit.Split('\n', 3);

                var parents = parts[0];
                var subject = parts[1];
                var message = parts[2];

                if (releaseTag is null
                    && IsRepositoryInitialisationCommit(parents, subject))
                {
                    continue;
                }

                commits.Add(message.TrimEnd('\r', '\n'));
            }

            return commits;
        }

        private static async Task EnsureFullHistoryAsync(string path)
        {
            var output = await RunGitAsync(
                path,
                "rev-parse",
                "--is-shallow-repository");

            if (bool.Parse(output.Trim()))
            {
                throw new ShallowRepositoryException();
            }
        }

        private sealed record ReleaseTag(
            string Name,
            NuGetVersion Version);
    }

    internal sealed record ReleaseContext(
        NuGetVersion CurrentVersion,
        string Revision,
        IReadOnlyList<string> UnreleasedCommits);
}
