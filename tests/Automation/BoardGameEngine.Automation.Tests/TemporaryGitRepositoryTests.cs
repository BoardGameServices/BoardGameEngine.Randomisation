using BoardGameEngine.Automation.Tests.Helpers;

namespace BoardGameEngine.Automation.Tests
{
    public class TemporaryGitRepositoryTests
    {
        [Fact]
        public void TemporaryGitRepository_WhenDisposed_DeletesDirectory()
        {
            // Arrange
            string path;

            using (var repository = new TemporaryGitRepository())
            {
                repository.Commit("feat: introduce dice rolling");

                path = repository.Path;

                Assert.True(Directory.Exists(path));
            }

            // Assert
            Assert.False(Directory.Exists(path));
        }

        [Fact]
        public void TemporaryGitRepository_WhenCreated_InitialisesGitRepository()
        {
            // Arrange

            // Act
            using var repository = new TemporaryGitRepository();


            // Assert
            Assert.True(Directory.Exists(
                Path.Combine(repository.Path, ".git")));
        }
    }
}
