using System.Diagnostics;
using NuGet.Versioning;

namespace BoardGameEngine.Automation
{
    internal sealed class GitHistory
    {
        private static readonly NuGetVersion InitialVersion = new(0, 0, 0);

        internal static async Task<NuGetVersion> GetCurrentVersionAsync(string path)
        {
            var context = await GetReleaseContextAsync(path);

            return context.Version;
        }

        internal static async Task<IReadOnlyList<string>> GetUnreleasedCommitsAsync(string path)
        {
            var context = await GetReleaseContextAsync(path);

            if (string.IsNullOrEmpty(context.Revision))
            {
                return [];
            }

            var revisionRange = context.Version == InitialVersion
                ? context.Revision
                : $"v{context.Version}..{context.Revision}";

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

                if (context.Version == InitialVersion
                    && IsRepositoryInitialisationCommit(parents, subject))
                {
                    continue;
                }

                commits.Add(message.TrimEnd('\r', '\n'));
            }

            return commits;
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
                throw new InvalidOperationException(
                    $"Git command failed: {error}");
            }

            return output;
        }

        private static NuGetVersion ParseReleaseTag(string tag)
        {
            if (!NuGetVersion.TryParseStrict(tag[1..], out var version))
            {
                throw new FormatException(
                    $"Release tag '{tag}' is not a valid semantic version.");
            }

            return version;
        }

        private static async Task<(NuGetVersion Version, string Revision)> GetReleaseContextAsync(string path)
        {
            var revision = await RunGitAsync(
                path,
                "rev-parse",
                "--revs-only",
                "HEAD");

            if (string.IsNullOrWhiteSpace(revision))
            {
                return (InitialVersion, string.Empty);
            }

            revision = revision.Trim();

            var output = await RunGitAsync(
                path,
                "tag",
                $"--merged={revision}",
                "--list",
                "v[0-9]*");

            var tags = output.ReplaceLineEndings("\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries);

            var version = tags.Select(ParseReleaseTag)
                .Where(version => !version.IsPrerelease)
                .Max() ?? InitialVersion;

            return (version, revision);
        }

        private static bool IsRepositoryInitialisationCommit(
            string parents,
            string subject)
        {
            return string.IsNullOrEmpty(parents) &&
                subject == "Initial commit";
        }
    }
}
