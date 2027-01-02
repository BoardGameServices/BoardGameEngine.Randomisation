using System.Text.Json;
using BoardGameEngine.Automation.Tests.Helpers;

namespace BoardGameEngine.Automation.Tests
{
    public class VersionCalculatorTests
    {
        [Fact]
        public async Task RunAsync_WhenFirstFeatureIntroduced_ReportsSuccessfulMinorRelease()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repository.Path,
                output,
                error);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(0, result),
                () => Assert.Contains("Next version: 0.1.0", output.ToString()),
                () => Assert.Contains("Release required: True", output.ToString()),
                () => Assert.Empty(error.ToString()));
        }

        [Fact]
        public async Task RunAsync_WhenCommitTypeIsUnsupported_ReportsFailure()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("nonsense: introduce dice rolling");

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repository.Path,
                output,
                error);

            // Assert
            Assert.Equal(1, result);
            Assert.Contains("Unsupported commit type.", error.ToString());
            Assert.Empty(output.ToString());
        }

        [Fact]
        public async Task RunAsync_WhenReleaseTagIsMalformed_ReportsFailure()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v1-invalid");

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repository.Path,
                output,
                error);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(1, result),
                () => Assert.Contains("v1-invalid", error.ToString()),
                () => Assert.Empty(output.ToString()));
        }

        [Fact]
        public async Task RunAsync_WhenGitCommandFails_ReportsFailure()
        {
            // Arrange
            using var directory = new TemporaryDirectory();
            using var output = new StringWriter();
            using var error = new StringWriter();

            var gitFile = Path.Combine(directory.Path, ".git");

            await File.WriteAllTextAsync(
                gitFile,
                "invalid",
                TestContext.Current.CancellationToken);

            // Act
            var result = await VersionCalculator.RunAsync(
                directory.Path,
                output,
                error);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(1, result),
                () => Assert.Contains("Git command failed:", error.ToString()),
                () => Assert.Empty(output.ToString()));
        }

        [Fact]
        public async Task RunAsync_WhenOnlyDocumentationChangesExist_ReportsNoReleaseRequired()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");

            repository.Commit("docs: update README");

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repository.Path,
                output,
                error);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(0, result),
                () => Assert.Contains("Next version: 0.1.0", output.ToString()),
                () => Assert.Contains("Release required: False", output.ToString()),
                () => Assert.Empty(error.ToString()));
        }

        [Fact]
        public async Task RunAsync_WhenJsonOutputRequested_ReturnsExpectedJsonContract()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");

            var expectedRevision = repository.GetCurrentCommitHash();

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repositoryPath: repository.Path,
                output: output,
                error: error,
                args: ["--json"]);

            // Assert
            using var document = JsonDocument.Parse(output.ToString());

            var root = document.RootElement;

            Assert.Multiple(
                () => Assert.Equal(0, result),
                () => Assert.Empty(error.ToString()),
                () => Assert.Equal(JsonValueKind.Object, root.ValueKind),
                () => Assert.Equal("0.0.0", root.GetProperty("currentVersion").GetString()),
                () => Assert.Equal("0.1.0", root.GetProperty("nextVersion").GetString()),
                () => Assert.Equal("Minor", root.GetProperty("increment").GetString()),
                () => Assert.True(root.GetProperty("releaseRequired").GetBoolean()),
                () => Assert.Equal(expectedRevision, root.GetProperty("revision").GetString()),
                () => Assert.Equal(1, root.GetProperty("unreleasedCommitCount").GetInt32()));
        }

        [Fact]
        public async Task RunAsync_WhenOnlyDocumentationChangesExist_ReturnsNoReleaseRequiredInJson()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v0.1.0");
            repository.Commit("docs: update README");

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repositoryPath: repository.Path,
                output: output,
                error: error,
                args: ["--json"]);

            // Assert
            using var document = JsonDocument.Parse(output.ToString());

            var root = document.RootElement;

            Assert.Multiple(
                () => Assert.Equal(0, result),
                () => Assert.Empty(error.ToString()),
                () => Assert.Equal("0.1.0", root.GetProperty("currentVersion").GetString()),
                () => Assert.Equal("0.1.0", root.GetProperty("nextVersion").GetString()),
                () => Assert.Equal("None", root.GetProperty("increment").GetString()),
                () => Assert.False(root.GetProperty("releaseRequired").GetBoolean()));
        }

        [Theory]
        [InlineData("--unknown")]
        [InlineData("--jsom")]
        [InlineData("--json", "--unknown")]
        [InlineData("--json", "--json")]
        public async Task RunAsync_WhenArgumentsAreUnsupported_ReportsFailure(params string[] args)
        {
            // Arrange
            using var repository = new TemporaryGitRepository();

            using var output = new StringWriter();
            using var error = new StringWriter();

            // Act
            var result = await VersionCalculator.RunAsync(
                repositoryPath: repository.Path,
                output: output,
                error: error,
                args: args);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(1, result),
                () => Assert.Contains("Unsupported arguments.", error.ToString()),
                () => Assert.Empty(output.ToString()));
        }

        [Fact]
        public async Task RunAsync_WhenRepositoryIsShallow_ReportsFailure()
        {
            // Arrange
            using var repository = new TemporaryGitRepository();
            using var shallowRepository = new TemporaryDirectory();
            using var output = new StringWriter();
            using var error = new StringWriter();

            repository.Commit("feat: introduce dice rolling");
            repository.Tag("v1.2.3");
            repository.Commit("feat: introduce shuffling");

            repository.CloneShallow(shallowRepository.Path);

            // Act
            var result = await VersionCalculator.RunAsync(
                shallowRepository.Path,
                output,
                error);

            // Assert
            Assert.Multiple(
                () => Assert.Equal(1, result),
                () => Assert.Contains("Version calculation requires a full Git history.", error.ToString()),
                () => Assert.Empty(output.ToString()));
        }
    }
}
