using System.Diagnostics;
using NuGet.Versioning;

namespace BoardGameEngine.Automation
{
    internal static class VersionRules
    {
        private static readonly string[] BreakingChangePrefixes =
        [
            "BREAKING CHANGE: ",
            "BREAKING-CHANGE: "
        ];

        private static readonly string[] FooterSeparators =
        [
            ": ",
            " #"
        ];

        internal static VersionIncrement ClassifyCommit(string commit)
        {
            commit = commit.ReplaceLineEndings("\n").TrimEnd('\n');

            var commitHeader = GetValidatedCommitHeader(commit);

            var hasBreakingChangeMarker = commitHeader.EndsWith('!');

            if (hasBreakingChangeMarker)
            {
                commitHeader = commitHeader[..^1];
            }

            var commitType = commitHeader.Split('(', 2)[0];

            var defaultIncrement = GetVersionIncrement(commitType);

            if (hasBreakingChangeMarker || HasBreakingChangeFooter(commit))
            {
                return VersionIncrement.Major;
            }

            return defaultIncrement;
        }

        internal static VersionIncrement DetermineHighestIncrement(IEnumerable<string> commits)
        {
            return commits
                .Select(ClassifyCommit)
                .DefaultIfEmpty(VersionIncrement.None)
                .Max();
        }

        internal static NuGetVersion CalculateNextVersion(
            NuGetVersion currentVersion,
            VersionIncrement increment)
        {
            var effectiveIncrement = increment == VersionIncrement.Major && currentVersion.Major == 0
                ? VersionIncrement.Minor
                : increment;

            return effectiveIncrement switch
            {
                VersionIncrement.Major => new NuGetVersion(currentVersion.Major + 1, 0, 0),
                VersionIncrement.Minor => new NuGetVersion(currentVersion.Major, currentVersion.Minor + 1, 0),
                VersionIncrement.Patch => new NuGetVersion(currentVersion.Major, currentVersion.Minor, currentVersion.Patch + 1),
                VersionIncrement.None => currentVersion,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(increment),
                    increment,
                    "Unsupported version increment."),
            };
        }

        private static string GetValidatedCommitHeader(string commit)
        {
            var commitTitle = commit.Split('\n', 2)[0];

            var commitParts = commitTitle.Split(':', 2);

            if (commitParts.Length != 2)
            {
                throw new ArgumentException(
                    "Commit must contain a colon.",
                    nameof(commit));
            }

            if (string.IsNullOrWhiteSpace(commitParts[1]))
            {
                throw new ArgumentException(
                    "Commit must contain a description.",
                    nameof(commit));
            }

            if (!commitParts[1].StartsWith(' '))
            {
                throw new ArgumentException(
                    "Commit description must start with a space.",
                    nameof(commit));
            }

            var commitHeader = commitParts[0];

            ValidateCommitScope(commitHeader);

            return commitHeader;
        }

        private static void ValidateCommitScope(string commitHeader)
        {
            var openingBracket = commitHeader.IndexOf('(');
            var closingBracket = commitHeader.IndexOf(')');

            if (openingBracket == -1 && closingBracket == -1)
            {
                return;
            }

            if (openingBracket == -1 || closingBracket < openingBracket)
            {
                throw new ArgumentException(
                    "Commit scope must be enclosed in parentheses.",
                    nameof(commitHeader));
            }

            var suffix = commitHeader[(closingBracket + 1)..];

            if (suffix is not ("" or "!"))
            {
                throw new ArgumentException(
                    "Commit scope must be followed by a colon or an exclamation mark.",
                    nameof(commitHeader));
            }

            var scope = commitHeader[(openingBracket + 1)..closingBracket];

            if (scope.Contains('('))
            {
                throw new ArgumentException(
                    "Commit scope must not contain parentheses.",
                    nameof(commitHeader));
            }

            if (string.IsNullOrWhiteSpace(scope))
            {
                throw new ArgumentException(
                    "Commit scope must not be empty if present.",
                    nameof(commitHeader));
            }
        }

        private static bool HasBreakingChangeFooter(string commit)
        {
            var commitSections = commit.Split("\n\n", 2);

            if (commitSections.Length < 2)
            {
                return false;
            }

            var remainingLines = commitSections[1].Split('\n');

            var state = CommitParsingState.ParagraphStart;

            foreach (var line in remainingLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    state = state == CommitParsingState.Body
                        ? CommitParsingState.ParagraphStart
                        : state;

                    continue;
                }

                if (state == CommitParsingState.Body)
                {
                    continue;
                }

                if (TryGetFooterValue(line, out var value))
                {
                    if (!IsBreakingChangeFooter(line))
                    {
                        state = CommitParsingState.Footer;
                        continue;
                    }

                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        return true;
                    }

                    state = CommitParsingState.AwaitingBreakingChangeDescription;
                    continue;
                }

                switch (state)
                {
                    case CommitParsingState.AwaitingBreakingChangeDescription:
                        return true;

                    case CommitParsingState.ParagraphStart:
                        state = CommitParsingState.Body;
                        break;

                    case CommitParsingState.Footer:
                        break;

                    case CommitParsingState.Body:
                        throw new UnreachableException(
                            "Body content should have been handled before processing footer declarations.");

                    default:
                        throw new InvalidOperationException(
                            $"Unsupported commit parsing state: {state}.");
                }
            }

            return false;
        }

        private static VersionIncrement GetVersionIncrement(string commitType)
        {
            switch (commitType.ToLowerInvariant())
            {
                case "feat":
                    return VersionIncrement.Minor;
                case "fix":
                case "perf":
                    return VersionIncrement.Patch;
                case "docs":
                case "style":
                case "refactor":
                case "test":
                case "chore":
                case "ci":
                case "build":
                    return VersionIncrement.None;
                default:
                    throw new ArgumentException(
                        "Unsupported commit type.", nameof(commitType));
            }
        }

        private static bool IsBreakingChangeFooter(string line)
        {
            return BreakingChangePrefixes.Any(prefix =>
                line.StartsWith(prefix, StringComparison.Ordinal));
        }

        private static int GetFooterSeparatorIndex(string line)
        {
            return FooterSeparators
                .Select(separator => line.IndexOf(separator, StringComparison.Ordinal))
                .Where(index => index >= 0)
                .DefaultIfEmpty(-1)
                .Min();
        }

        private static bool TryGetFooterValue(string line, out string value)
        {
            value = string.Empty;

            var separatorIndex = GetFooterSeparatorIndex(line);

            if (separatorIndex <= 0)
            {
                return false;
            }

            var token = line[..separatorIndex];

            if (token != "BREAKING CHANGE" &&
                !token.All(character => char.IsLetterOrDigit(character) || character == '-'))
            {
                return false;
            }

            value = line[(separatorIndex + 2)..];

            return true;
        }

        private enum CommitParsingState
        {
            ParagraphStart,
            Body,
            Footer,
            AwaitingBreakingChangeDescription
        }
    }

    internal enum VersionIncrement
    {
        None = 0,
        Patch = 1,
        Minor = 2,
        Major = 3
    }
}
