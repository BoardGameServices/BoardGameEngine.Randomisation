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
    }
}
