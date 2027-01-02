namespace BoardGameEngine.Automation
{
    internal sealed class ShallowRepositoryException : InvalidOperationException
    {
        internal ShallowRepositoryException()
            : base("Version calculation requires a full Git history. " +
                   "The repository is shallow. Fetch the complete history and try again.")
        {
        }
    }
}
