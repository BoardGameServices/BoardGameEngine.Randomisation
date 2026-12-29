using BoardGameEngine.Automation.Tests.Helpers;
using NuGet.Versioning;

namespace BoardGameEngine.Automation.Tests
{
    public class GitHistoryTests
    {
        [Fact]
        public async Task GetCurrentVersionAsync_WhenNoReleaseTagsExist_ReturnsZeroVersionAsync()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 0, 0), result);
        }

        [Fact]
        public async Task GetCurrentVersionAsync_WhenReleaseTagExists_ReturnsTaggedVersionAsync()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result);
        }

        [Theory]
        [InlineData("v0.1.0", "v0.1.1", "0.1.1")]
        [InlineData("v0.9.0", "v0.10.0", "0.10.0")]
        [InlineData("v0.1.99", "v0.2.0", "0.2.0")]
        [InlineData("v1.9.9", "v2.0.0", "2.0.0")]
        [InlineData("v1.9.10", "v1.9.9", "1.9.10")]
        public async Task GetCurrentVersionAsync_WhenMultipleReleaseTagsExist_ReturnsHighestVersion(
            string firstTag,
            string secondTag,
            string expected)
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag(firstTag);

            repository.Commit("fix: correct dice bounds");
            repository.Tag(secondTag);

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(NuGetVersion.Parse(expected), result);
        }

        [Fact]
        public async Task GetCurrentVersionAsync_WhenPrereleaseTagExists_ReturnsHighestStableVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("feat: introduce shuffling");
            repository.Tag("v0.2.0-beta.1");

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result);
        }

        [Fact]
        public async Task GetCurrentVersionAsync_WhenOnlyPrereleaseTagsExist_ReturnsZeroVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0-beta.1");

            repository.Commit("fix: correct dice bounds");
            repository.Tag("v0.1.0-beta.2");

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 0, 0), result);
        }

        [Fact]
        public async Task GetCurrentVersionAsync_WhenHigherVersionExistsOnUnmergedBranch_IgnoresTag()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.CreateBranch("experimental");
            repository.Commit("feat: experimental functionality");
            repository.Tag("v2.0.0");

            repository.SwitchBranch("main");

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result);
        }

        [Fact]
        public async Task GetCurrentVersionAsync_WhenUnrelatedTagsExist_IgnoresThem()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");
            repository.Tag("deployment");
            repository.Tag("versioning-baseline");

            // Act
            var result = await GitHistory.GetCurrentVersionAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result);
        }

        [Theory]
        [InlineData("v1-invalid")]
        [InlineData("v1.2")]
        [InlineData("v1.2.3.4")]
        [InlineData("v0.2,0")]
        public async Task GetCurrentVersionAsync_WhenReleaseTagIsMalformed_ThrowsFormatException(string tag)
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag(tag);

            // Act & Assert
            await Assert.ThrowsAsync<FormatException>(
                () => GitHistory.GetCurrentVersionAsync(repository.Path));
        }
    }
}
