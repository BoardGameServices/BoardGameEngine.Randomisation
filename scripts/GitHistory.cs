using System.Diagnostics;
using NuGet.Versioning;

namespace BoardGameEngine.Automation
{
    internal sealed class GitHistory
    {
        private static readonly NuGetVersion InitialVersion = new(0, 0, 0);

        internal static async Task<NuGetVersion> GetCurrentVersionAsync(string path)
        {
            var revision = await RunGitAsync(
                path, "rev-parse", "--revs-only", "HEAD");

            if (string.IsNullOrWhiteSpace(revision))
            {
                return InitialVersion;
            }

            var output = await RunGitAsync(
                path, "tag", $"--merged={revision.Trim()}", "--list", "v[0-9]*");

            var tags = output.ReplaceLineEndings("\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries);

            return tags.Select(ParseReleaseTag)
                .Where(version => !version.IsPrerelease)
                .Max()
                    ?? InitialVersion;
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
    }
}
