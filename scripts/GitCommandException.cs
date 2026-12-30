namespace BoardGameEngine.Automation
{
    internal sealed class GitCommandException : Exception
    {
        internal int ExitCode { get; }

        internal GitCommandException(int exitCode, string message)
            : base(message)
        {
            ExitCode = exitCode;
        }
    }
}
