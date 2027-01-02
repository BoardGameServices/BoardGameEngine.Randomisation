using BoardGameEngine.Automation.Tests.Helpers;

namespace BoardGameEngine.Automation.Tests
{
    public class TemporaryDirectoryTests
    {
        [Fact]
        public void TemporaryDirectory_WhenDisposed_DeletesReadOnlyFiles()
        {
            // Arrange
            string path;

            using (var directory = new TemporaryDirectory())
            {
                path = directory.Path;

                var file = Path.Combine(path, "readonly.txt");

                File.WriteAllText(file, "Test content");
                File.SetAttributes(file, FileAttributes.ReadOnly);
            }

            // Assert
            Assert.False(Directory.Exists(path));
        }

        [Fact]
        public void TemporaryDirectory_WhenDisposedMultipleTimes_DoesNotThrow()
        {
            // Arrange
            var directory = new TemporaryDirectory();

            // Act
            directory.Dispose();

            var exception = Record.Exception(() => directory.Dispose());

            // Assert
            Assert.Null(exception);
        }
    }
}
