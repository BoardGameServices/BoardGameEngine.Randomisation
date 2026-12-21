namespace BoardGameEngine.Randomisation
{
    /// <summary>
    /// Provides dice rolling operations.
    /// </summary>
    public interface IDiceRoller
    {
        /// <summary>
        /// Rolls a single six-sided die.
        /// </summary>
        /// <returns>
        /// An integer between 1 and 6 inclusive, with each
        /// possible outcome having an equal probability.
        /// </returns>
        int RollSixSidedDie();
    }
}
