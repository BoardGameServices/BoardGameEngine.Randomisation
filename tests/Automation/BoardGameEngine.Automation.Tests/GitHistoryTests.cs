using BoardGameEngine.Automation.Tests.Helpers;
using NuGet.Versioning;

namespace BoardGameEngine.Automation.Tests
{
    public class GitHistoryTests
    {
        [Fact]
        public async Task GetReleaseContextAsync_WhenRepositoryIsEmpty_ReturnsInitialVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 0, 0), result.CurrentVersion);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenReleaseTagExists_ReturnsTaggedVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result.CurrentVersion);
        }

        [Theory]
        [InlineData("v0.1.0", "v0.1.1", "0.1.1")]
        [InlineData("v0.9.0", "v0.10.0", "0.10.0")]
        [InlineData("v0.1.99", "v0.2.0", "0.2.0")]
        [InlineData("v1.9.9", "v2.0.0", "2.0.0")]
        [InlineData("v1.9.10", "v1.9.9", "1.9.10")]
        public async Task GetReleaseContextAsync_WhenMultipleReleaseTagsExist_ReturnsHighestVersion(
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
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(NuGetVersion.Parse(expected), result.CurrentVersion);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenPrereleaseTagExists_ReturnsHighestStableVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("feat: introduce shuffling");
            repository.Tag("v0.2.0-beta.1");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result.CurrentVersion);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenOnlyPrereleaseTagsExist_ReturnsInitialVersion()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0-beta.1");

            repository.Commit("fix: correct dice bounds");
            repository.Tag("v0.1.0-beta.2");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 0, 0), result.CurrentVersion);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenHigherVersionExistsOnUnmergedBranch_IgnoresTag()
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
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result.CurrentVersion);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenUnrelatedTagsExist_IgnoresThem()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");
            repository.Tag("deployment");
            repository.Tag("versioning-baseline");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(new NuGetVersion(0, 1, 0), result.CurrentVersion);
        }

        [Theory]
        [InlineData("v1-invalid")]
        [InlineData("v1.2")]
        [InlineData("v1.2.3.4")]
        [InlineData("v0.2,0")]
        public async Task GetReleaseContextAsync_WhenReleaseTagIsMalformed_ThrowsFormatException(string tag)
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag(tag);

            // Act & Assert
            await Assert.ThrowsAsync<FormatException>(
                () => GitHistory.GetReleaseContextAsync(repository.Path));
        }

        [Theory]
        [InlineData("v0.0.0")]
        [InlineData("v0.1.0")]
        [InlineData("v1.2.3+build.7")]
        public async Task GetReleaseContextAsync_WhenHeadIsTaggedForRelease_ReturnsNoUnreleasedCommits(string tag)
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag(tag);

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Empty(result.UnreleasedCommits);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenSingleUnreleasedCommitExists_ReturnsCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");
            repository.Commit("fix: correct dice bounds");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            var commit = Assert.Single(result.UnreleasedCommits);
            Assert.Equal("fix: correct dice bounds", commit);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenMultipleUnreleasedCommitsExist_ReturnsAllUnreleasedCommits()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("fix: correct dice bounds");
            repository.Commit("docs: update README");
            repository.Commit("feat: introduce shuffling");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "fix: correct dice bounds",
                "docs: update README",
                "feat: introduce shuffling"
            ];

            Assert.Equivalent(expected, result.UnreleasedCommits, strict: true);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenCommitContainsBreakingChangeFooter_PreservesCompleteMessage()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            const string message = "feat: change API\n\nBREAKING CHANGE: Remove existing method.";

            repository.Commit(message);

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            var commit = Assert.Single(result.UnreleasedCommits);
            Assert.Equal(message, commit);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenNoReleaseTagsExist_ReturnsAllCommits()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("chore: establish repository conventions");
            repository.Commit("feat: introduce dice rolling");
            repository.Commit("docs: update README");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "chore: establish repository conventions",
                "feat: introduce dice rolling",
                "docs: update README"
            ];

            Assert.Equivalent(expected, result.UnreleasedCommits, strict: true);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenRepositoryIsEmpty_ReturnsNoUnreleasedCommits()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Empty(result.UnreleasedCommits);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenRootIsInitialCommit_ExcludesInitialCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("Initial commit");
            repository.Commit("chore: establish repository conventions");
            repository.Commit("feat: introduce dice rolling");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            string[] expected =
            [
                "chore: establish repository conventions",
                "feat: introduce dice rolling"
            ];

            Assert.Equivalent(expected, result.UnreleasedCommits, strict: true);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenNonRootCommitHasInitialCommitSubject_IncludesCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Commit("Initial commit");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Contains("Initial commit", result.UnreleasedCommits);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenInitialCommitSubjectDiffersInCase_IncludesRootCommit()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("Initial Commit");

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal("Initial Commit", Assert.Single(result.UnreleasedCommits));
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenRepositoryIsEmpty_ReturnsEmptyRevision()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Empty(result.Revision);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenUnreleasedCommitExists_ReturnsCurrentRevision()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("fix: correct dice bounds");

            var expectedRevision = repository.GetCurrentCommitHash();

            // Act
            var result = await GitHistory.GetReleaseContextAsync(repository.Path);

            // Assert
            Assert.Equal(expectedRevision, result.Revision);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenGitCommandFails_ThrowsGitCommandException()
        {
            // Arrange
            using var directory = new TemporaryDirectory();

            var gitFile = Path.Combine(directory.Path, ".git");

            await File.WriteAllTextAsync(
                gitFile,
                "invalid",
                TestContext.Current.CancellationToken);

            // Act
            var exception = await Assert.ThrowsAsync<GitCommandException>(
                () => GitHistory.GetReleaseContextAsync(directory.Path));

            // Assert
            Assert.NotEqual(0, exception.ExitCode);
        }

        [Fact]
        public async Task GetReleaseContextAsync_WhenRepositoryIsShallow_ThrowsShallowRepositoryException()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();
            using var shallowRepository = new TemporaryDirectory();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v1.2.3");
            repository.Commit("feat: introduce shuffling");

            repository.CloneShallow(shallowRepository.Path);

            // Act & Assert
            await Assert.ThrowsAsync<ShallowRepositoryException>(() => GitHistory.GetReleaseContextAsync(shallowRepository.Path));
        }
    }
}
