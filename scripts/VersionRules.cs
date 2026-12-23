namespace BoardGameEngine.Automation
{
    internal static class VersionRules
    {
        private static readonly string[] BreakingChangePrefixes =
        [
            "BREAKING CHANGE: ",
            "BREAKING-CHANGE: "
        ];

        internal static VersionIncrement ClassifyCommit(string commit)
        {
            commit = commit.ReplaceLineEndings("\n").TrimEnd('\n');

            var commitHeader = GetValidatedCommitHeader(commit);

            if (commitHeader.EndsWith('!') || HasBreakingChangeFooter(commit))
            {
                return VersionIncrement.Major;
            }

            var commitType = commitHeader.Split('(', 2)[0];

            return GetVersionIncrement(commitType);
        }

        private static string GetValidatedCommitHeader(string commit)
        {
            var commitTitle = commit.Split('\n', 2)[0];

            var commitParts = commitTitle.Split(':', 2);

            if (commitParts.Length != 2)
            {
                throw new ArgumentException(
                    "Commit must contain a colon.", nameof(commit));
            }

            if (string.IsNullOrWhiteSpace(commitParts[1]))
            {
                throw new ArgumentException(
                    "Commit must contain a description.", nameof(commit));
            }

            if (!commitParts[1].StartsWith(' '))
            {
                throw new ArgumentException(
                    "Commit description must start with a space.", nameof(commit));
            }

            return commitParts[0];
        }

        private static bool HasBreakingChangeFooter(string commit)
        {
            var commitSections = commit.Split("\n\n");

            var commitFooter = commitSections.Length > 1
                ? commitSections[^1]
                : string.Empty;

            var commitFooterLines = commitFooter.Split('\n');

            return commitFooterLines.Any(IsBreakingChangeFooter);
        }

        private static VersionIncrement GetVersionIncrement(string commitType)
        {
            switch (commitType)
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
    }

    internal enum VersionIncrement
    {
        None,
        Patch,
        Minor,
        Major
    }
}
