namespace BoardGameEngine.Automation.Tests.Helpers
{
    internal sealed class TemporaryDirectory : IDisposable
    {
        private readonly DirectoryInfo _directory;

        internal string Path => _directory.FullName;

        internal TemporaryDirectory()
        {
            _directory = Directory.CreateTempSubdirectory("BoardGameEngine-");
        }

        public void Dispose()
        {
            if (!Directory.Exists(Path))
            {
                return;
            }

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
