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

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenNoUnreleasedCommitsExist_ReturnsEmptyCollection()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenSingleUnreleasedCommitExists_ReturnsCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");
            repository.Commit("fix: correct dice bounds");

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            var commit = Assert.Single(result);
            Assert.Equal("fix: correct dice bounds", commit);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenMultipleUnreleasedCommitsExist_ReturnsAllUnreleasedCommits()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("fix: correct dice bounds");
            repository.Commit("docs: update README");
            repository.Commit("feat: introduce shuffling");

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "fix: correct dice bounds",
                "docs: update README",
                "feat: introduce shuffling"
            ];

            Assert.Equivalent(expected, result, strict: true);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenCommitContainsBreakingChangeFooter_PreservesCompleteMessage()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            const string message =
                "feat: change API\n\nBREAKING CHANGE: Remove existing method.";

            repository.Commit(message);

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            var commit = Assert.Single(result);
            Assert.Equal(message, commit);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenNoReleaseTagsExist_ReturnsAllCommits()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("chore: establish repository conventions");
            repository.Commit("feat: introduce dice rolling");
            repository.Commit("docs: update README");

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "chore: establish repository conventions",
                "feat: introduce dice rolling",
                "docs: update README"
            ];

            Assert.Equivalent(expected, result, strict: true);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetUnreleasedCommitsAsync_WhenRootIsInitialCommit_ExcludesInitialCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("Initial commit");
            repository.Commit("chore: establish repository conventions");
            repository.Commit("feat: introduce dice rolling");

            // Act
            var result = await GitHistory.GetUnreleasedCommitsAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "chore: establish repository conventions",
                "feat: introduce dice rolling"
            ];

            Assert.Equivalent(expected, result, strict: true);
        }
    }
}
