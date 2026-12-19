namespace BoardGameEngine.Randomisation.UnitTests
{
    public class TestDiscoveryTests
    {
        [Fact]
        public void RunnerProvidesAnActiveTestContext()
        {
            Assert.NotNull(TestContext.Current.Test);
        }
    }
}
