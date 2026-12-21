namespace BoardGameEngine.Randomisation
{
    /// <summary>
    /// Provides randomised dice rolling operations.
    /// </summary>
    public class DiceRoller : IDiceRoller
    {
        private const int NumberOfSides = 6;

        private readonly Random _random;

        /// <summary>
        /// Initialises a new instance of the <see cref="DiceRoller"/> class
        /// using the default source of randomness.
        /// </summary>
        public DiceRoller()
            : this(Random.Shared)
        {
        }

        internal DiceRoller(Random random)
        {
            _random = random;
        }

        /// <inheritdoc />
        public int RollSixSidedDie()
        {
            return _random.Next(1, NumberOfSides + 1);
        }
    }
}
