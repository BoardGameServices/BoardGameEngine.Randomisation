using BoardGameEngine.Automation;

namespace BoardGameEngine.Randomisation.UnitTests.Automation
{
    public class VersionRulesTests
    {
        [Fact]
        public void ClassifyCommit_WhenFeatureAdded_ReturnsMinor()
        {
            // Arrange
            const string commit = "feat: introduce shuffling";

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.Minor, result);
        }

        [Theory]
        [InlineData("fix: correct dice bounds")]
        [InlineData("perf: reduce allocation overhead")]
        [InlineData("fix(dice): correct dice bounds")]
        [InlineData("fix(dice): correct the bounds!")]
        public void ClassifyCommit_WhenPatchRequired_ReturnsPatch(string commit)
        {
            // Arrange

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.Patch, result);
        }

        [Theory]
        [InlineData("feat!: change the return type")]
        [InlineData("feat(dice)!: change the return type")]
        [InlineData("fix!: remove deprecated behaviour")]
        [InlineData("fix(dice)!: remove deprecated behaviour")]
        [InlineData("refactor(contracts)!: reorganise contract namespaces")]
        public void ClassifyCommit_WhenBreakingChange_ReturnsMajor(string commit)
        {
            // Arrange

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.Major, result);
        }

        [Theory]
        [InlineData("docs: update README\n\nbreaking change: example")]
        [InlineData("docs: update README\n\nBreaking Change: example")]
        [InlineData("docs: update README\n\nThis mentions BREAKING CHANGE: as an example.")]
        public void ClassifyCommit_WhenBreakingChangeMarkerIsInvalid_ReturnsNone(string commit)
        {
            // Arrange

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.None, result);
        }

        [Theory]
        [InlineData("feat: change API\n\nBREAKING CHANGE: Remove existing method.")]
        [InlineData("fix(dice): correct behaviour\n\nBREAKING-CHANGE: Remove support for zero.")]
        [InlineData("feat: change API\r\n\r\nBREAKING CHANGE: Remove existing method.")]
        [InlineData("refactor(contracts): reorganise namespaces\n\nBREAKING CHANGE: Consumers must update their namespace imports.")]
        [InlineData("feat: change API\n\nBREAKING CHANGE: Remove existing method.\n")]
        [InlineData("feat: change API\r\n\r\nBREAKING CHANGE: Remove existing method.\r\n")]
        [InlineData("feat: change API\n\nBREAKING CHANGE: Remove existing method.\n\n")]
        [InlineData("feat: change API\n\nBREAKING CHANGE: Remove existing method.\nRefs: #123")]
        [InlineData("feat: change API\n\nRefs: #123\nBREAKING CHANGE: Remove existing method.\nReviewed-by: Matt")]
        [InlineData("feat: change API\r\n\r\nBREAKING CHANGE: Remove existing method.\r\nRefs: #123")]
        public void ClassifyCommit_WhenBreakingChangeInFooter_ReturnsMajor(string commit)
        {
            // Arrange

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.Major, result);
        }

        [Theory]
        [InlineData("docs: explain BREAKING CHANGE: declarations")]
        [InlineData("test: add dice rolling tests")]
        [InlineData("style: correct formatting")]
        [InlineData("refactor: simplify dice rolling")]
        [InlineData("ci: update build workflow")]
        [InlineData("chore: update repository configuration")]
        public void ClassifyCommit_WhenReleaseNotRequired_ReturnsNone(string commit)
        {
            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(VersionIncrement.None, result);
        }

        [Fact]
        public void ClassifyCommit_WhenColonIsMissing_ThrowsArgumentException()
        {
            // Arrange
            const string commit = "feat";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Theory]
        [InlineData("feat:")]
        [InlineData("feat: ")]
        [InlineData("feat:   ")]
        public void ClassifyCommit_WhenDescriptionIsMissing_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Fact]
        public void ClassifyCommit_WhenSpaceAfterColonIsMissing_ThrowsArgumentException()
        {
            // Arrange
            const string commit = "feat:introduce shuffling";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Fact]
        public void ClassifyCommit_WhenDescriptionIsMissingButBodyExists_ThrowsArgumentException()
        {
            // Arrange
            const string commit = "feat: \n\nIntroduce support for shuffling collections.";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Fact]
        public void ClassifyCommit_WhenDescriptionIsMissingButBreakingChangeFooterExists_ThrowsArgumentException()
        {
            // Arrange
            const string commit = "feat: \n\nBREAKING CHANGE: Remove existing method.";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }
    }
}
