using System.Diagnostics;

namespace BoardGameEngine.Automation.Tests.Helpers
{
    internal sealed class TemporaryGitRepository : IDisposable
    {
        private readonly DirectoryInfo _directory;

        internal string Path => _directory.FullName;

        internal TemporaryGitRepository()
        {
            _directory = Directory.CreateTempSubdirectory("BoardGameEngine-");

            try
            {
                RunGit("init", "--quiet");
                RunGit("config", "--local", "user.name", "Integration Tests");
                RunGit("config", "--local", "user.email", "tests@example.com");
                RunGit("config", "--local", "commit.gpgSign", "false");
                RunGit("config", "--local", "tag.gpgSign", "false");
            }
            catch
            {
                DeleteRepository();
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

        public void Dispose()
        {
            DeleteRepository();
        }

        private string RunGit(params string[] arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "git",
                WorkingDirectory = _directory.FullName,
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

        private void DeleteRepository()
        {
            foreach (var file in _directory.EnumerateFiles(
                "*", SearchOption.AllDirectories))
            {
                if (file.IsReadOnly)
                {
                    file.IsReadOnly = false;
                }
            }

            _directory.Delete(recursive: true);
        }
    }
}
