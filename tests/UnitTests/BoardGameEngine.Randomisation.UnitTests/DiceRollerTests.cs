using NSubstitute;

namespace BoardGameEngine.Randomisation.UnitTests
{
    public class DiceRollerTests
    {
        [Fact]
        public void RollSixSidedDie_WhenCalled_ReturnsValueBetweenOneAndSixInclusive()
        {
            // Arrange
            var diceRoller = new DiceRoller();

            // Act
            var result = diceRoller.RollSixSidedDie();

            // Assert
            Assert.InRange(result, 1, 6);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        public void RollSixSidedDie_WhenRandomNumberIsGenerated_ReturnsGeneratedValue(int expected)
        {
            // Arrange
            var random = Substitute.For<Random>();

            random.Next(1, 7).Returns(expected);

            var diceRoller = new DiceRoller(random);

            // Act
            var result = diceRoller.RollSixSidedDie();

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void RollSixSidedDie_WhenCalledRepeatedly_ReturnsEachGeneratedValue()
        {
            // Arrange
            var random = Substitute.For<Random>();

            random.Next(1, 7).Returns(3, 3, 6, 1);

            var diceRoller = new DiceRoller(random);

            // Act
            var results = new[]
            {
                diceRoller.RollSixSidedDie(),
                diceRoller.RollSixSidedDie(),
                diceRoller.RollSixSidedDie(),
                diceRoller.RollSixSidedDie()
            };

            // Assert
            Assert.Equal([3, 3, 6, 1], results);
            random.Received(4).Next(1, 7);
        }
    }
}
