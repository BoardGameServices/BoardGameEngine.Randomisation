using System.Diagnostics;

namespace BoardGameEngine.Automation.Tests.Helpers
{
    internal sealed class TemporaryGitRepository : IDisposable
    {
        private readonly TemporaryDirectory _directory;

        internal string Path => _directory.Path;

        internal TemporaryGitRepository()
        {
            _directory = new TemporaryDirectory();

            try
            {
                RunGit("init", "--quiet", "--initial-branch=main");
                RunGit("config", "--local", "user.name", "Integration Tests");
                RunGit("config", "--local", "user.email", "tests@example.com");
                RunGit("config", "--local", "commit.gpgSign", "false");
                RunGit("config", "--local", "tag.gpgSign", "false");
            }
            catch
            {
                _directory.Dispose();
                throw;
            }
        }

        public void Commit(string message)
        {
            RunGit("commit", "--allow-empty", "--quiet", "-m", message);
        }

        public void Tag(string tag)
        {
            RunGit("tag", tag);
        }
        public void CreateBranch(string branch)
        {
            RunGit("switch", "-c", branch);
        }

        public void SwitchBranch(string branch)
        {
            RunGit("switch", branch);
        }

        public string GetCurrentCommitHash()
        {
            return RunGit("log", "-1", "--format=%H").Trim();
        }

        public void CloneShallow(string destination)
        {
            RunGit("clone", "--depth", "1", "--no-local", ".", destination);
        }

        public void Dispose()
        {
            _directory.Dispose();
        }

        private string RunGit(params string[] arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "git",
                WorkingDirectory = _directory.Path,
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

            var errorTask = process.StandardError.ReadToEndAsync();
            var output = process.StandardOutput.ReadToEnd();

            process.WaitForExit();

            var error = errorTask.GetAwaiter().GetResult();

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"Git command failed: {error}");
            }

            return output;
        }
    }
}
