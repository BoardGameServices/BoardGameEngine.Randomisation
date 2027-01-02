using NuGet.Versioning;

namespace BoardGameEngine.Automation.Tests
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
        [InlineData("build!: remove support for .NET 10")]
        [InlineData("build(deps)!: upgrade runtime dependency")]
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
        [InlineData("docs: explain conventions\n\nThe following is an example:\nBREAKING CHANGE: Remove existing method.")]
        [InlineData("docs: update README\n\nBREAKING CHANGE: ")]
        [InlineData("docs: update README\n\nBREAKING-CHANGE: ")]
        [InlineData("docs: update README\n\nBREAKING CHANGE:    ")]
        [InlineData("docs: update README\n\nRefs: #123\nBREAKING CHANGE: ")]
        [InlineData("docs: update README\n\nBREAKING CHANGE: \nRefs: #123")]
        [InlineData("docs: update README\n\nBREAKING CHANGE: \n\nRefs: #123")]
        [InlineData("docs: update README\n\nBREAKING CHANGE: \n   \n")]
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
        [InlineData("refactor: replace API\n\nBREAKING CHANGE: Remove existing method.\n\nConsumers must migrate to the replacement method.")]
        [InlineData("fix: correct behaviour\n\nBREAKING-CHANGE: Remove existing method.\n\nRefs: #123")]
        [InlineData("feat: change API\r\n\r\nBREAKING CHANGE: Remove existing method.\r\n\r\nMigration instructions.")]
        [InlineData("feat: change API\n\nCloses #123\nBREAKING CHANGE: Remove existing method.")]
        [InlineData("feat: change API\n\nCloses #123: Resolve issue\nBREAKING CHANGE: Remove existing method.")]
        [InlineData("refactor: replace API\n\nBREAKING CHANGE: \nConsumers must migrate.")]
        [InlineData("refactor: replace API\n\nBREAKING-CHANGE: \nConsumers must migrate.")]
        [InlineData("refactor: replace API\n\nBREAKING CHANGE: \n\nConsumers must migrate.")]
        [InlineData("refactor: replace API\r\n\r\nBREAKING CHANGE: \r\nConsumers must migrate.")]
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
        [InlineData("build: update .NET SDK")]
        [InlineData("build(deps): update NSubstitute")]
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

        [Theory]
        [InlineData("feat(): add rolling")]
        [InlineData("feat()!: replace rolling")]
        [InlineData("feat( ): add rolling")]
        [InlineData("feat( )!: replace rolling")]
        public void ClassifyCommit_WhenScopeIsEmpty_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Theory]
        [InlineData("feat(dice: add rolling")]
        [InlineData("feat(dice!: replace rolling")]
        [InlineData("featdice): add rolling")]
        [InlineData("featdice)!: replace rolling")]
        [InlineData("feat)dice(: add rolling")]
        public void ClassifyCommit_WhenScopeHasInvalidParentheses_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Theory]
        [InlineData("feat(dice)extra: add rolling")]
        [InlineData("feat(dice)extra!: replace rolling")]
        [InlineData("feat(dice)!!: replace rolling")]
        [InlineData("feat(dice) : add rolling")]
        [InlineData("feat(dice) !: add rolling")]
        [InlineData("feat(dice)! : add rolling")]
        [InlineData("feat((dice): add rolling")]
        [InlineData("feat(di(ce): add rolling")]
        [InlineData("feat((dice)!: replace rolling")]
        [InlineData("feat(dice)): add rolling")]
        [InlineData("feat(di)ce): add rolling")]
        [InlineData("feat((dice)): add rolling")]
        [InlineData("feat(dice))!: replace rolling")]
        public void ClassifyCommit_WhenScopeHasInvalidSuffix_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Theory]
        [InlineData("feat!!: replace rolling")]
        [InlineData("feat!!!: replace rolling")]
        [InlineData("feat !: replace rolling")]
        public void ClassifyCommit_WhenBreakingChangeMarkerIsInvalid_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Theory]
        [InlineData("nonsense: update README")]
        [InlineData("nonsense!: update README")]
        [InlineData("nonsense(dice)!: replace rolling")]
        [InlineData("nonsense: update README\n\nBREAKING CHANGE: Remove existing method.")]
        public void ClassifyCommit_WhenCommitTypeIsUnsupported_ThrowsArgumentException(string commit)
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.ClassifyCommit(commit));
        }

        [Fact]
        public void DetermineHighestIncrement_WhenNoCommitsExist_ReturnsNone()
        {
            // Arrange
            string[] commits = [];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.None, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenSingleFixExists_ReturnsPatch()
        {
            // Arrange
            string[] commits = ["fix: correct dice bounds"];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.Patch, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenFixFollowedByFeature_ReturnsMinor()
        {
            // Arrange
            string[] commits =
            [
                "fix: correct dice bounds",
                "feat: introduce shuffling"
            ];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.Minor, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenFeatureFollowedByFix_ReturnsMinor()
        {
            // Arrange
            string[] commits =
            [
                "feat: introduce shuffling",
                "fix: correct dice bounds"
            ];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.Minor, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenNoCommitsRequireRelease_ReturnsNone()
        {
            // Arrange
            string[] commits =
            [
                "docs: update README",
                "refactor: simplify dice rolling",
                "chore: update repository settings"
            ];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.None, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenMultipleFixesExist_ReturnsPatch()
        {
            // Arrange
            string[] commits =
            [
                "fix: correct dice bounds",
                "fix: preserve the original collection"
            ];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.Patch, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenBreakingChangeBetweenFeatureAndFix_ReturnsMajor()
        {
            // Arrange
            string[] commits =
            [
                "feat: introduce shuffling",
                "refactor(dice)!: rename the roll method",
                "fix: preserve the original collection"
            ];

            // Act
            var result = VersionRules.DetermineHighestIncrement(commits);

            // Assert
            Assert.Equal(VersionIncrement.Major, result);
        }

        [Fact]
        public void DetermineHighestIncrement_WhenUnsupportedTypeFollowsBreakingChange_ThrowsArgumentException()
        {
            // Arrange
            string[] commits =
            [
                "refactor(dice)!: rename the roll method",
                "nonsense: update README"
            ];

            // Act & Assert
            Assert.Throws<ArgumentException>(() => VersionRules.DetermineHighestIncrement(commits));
        }

        [Theory]
        [InlineData("1.2.3", nameof(VersionIncrement.None), "1.2.3")]
        [InlineData("1.2.3", nameof(VersionIncrement.Patch), "1.2.4")]
        [InlineData("1.2.3", nameof(VersionIncrement.Minor), "1.3.0")]
        [InlineData("1.2.3", nameof(VersionIncrement.Major), "2.0.0")]
        [InlineData("0.1.2", nameof(VersionIncrement.Major), "0.2.0")]
        public void CalculateNextVersion_ReturnsExpectedVersion(
            string current,
            string increment,
            string expected)
        {
            // Arrange
            var currentVersion = NuGetVersion.Parse(current);
            var versionIncrement = Enum.Parse<VersionIncrement>(increment);
            var expectedVersion = NuGetVersion.Parse(expected);

            // Act
            var result = VersionRules.CalculateNextVersion(currentVersion, versionIncrement);

            // Assert
            Assert.Equal(expectedVersion, result);
        }

        [Fact]
        public void CalculateNextVersion_WhenIncrementIsUnsupported_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var currentVersion = new NuGetVersion(1, 2, 3);
            var increment = (VersionIncrement)99;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => VersionRules.CalculateNextVersion(currentVersion, increment));
        }

        [Theory]
        [InlineData("Feat: introduce shuffling", nameof(VersionIncrement.Minor))]
        [InlineData("FEAT: introduce shuffling", nameof(VersionIncrement.Minor))]
        [InlineData("FIX: correct dice bounds", nameof(VersionIncrement.Patch))]
        [InlineData("Perf(dice): reduce allocations", nameof(VersionIncrement.Patch))]
        [InlineData("Docs: update README", nameof(VersionIncrement.None))]
        [InlineData("REFACTOR(api)!: replace API", nameof(VersionIncrement.Major))]
        public void ClassifyCommit_WhenCommitTypeHasDifferentCasing_ReturnsExpectedIncrement(
            string commit,
            string expectedIncrement)
        {
            // Arrange
            var expected = Enum.Parse<VersionIncrement>(expectedIncrement);

            // Act
            var result = VersionRules.ClassifyCommit(commit);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
