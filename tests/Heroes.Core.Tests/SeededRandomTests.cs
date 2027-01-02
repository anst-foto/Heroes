using Heroes.Core.Randomness;

namespace Heroes.Core.Tests;

public class SeededRandomTests
{
    [Fact]
    public void SameSeed_ProducesSameSequence()
    {
        SeededRandom first = new(12345);
        SeededRandom second = new(12345);

        double[] firstValues = Enumerable.Range(0, 10).Select(_ => first.NextDouble()).ToArray();
        double[] secondValues = Enumerable.Range(0, 10).Select(_ => second.NextDouble()).ToArray();

        Assert.Equal(firstValues, secondValues);
    }

    [Fact]
    public void NextDouble_ReturnsValuesInUnitRange()
    {
        SeededRandom random = new(7);

        for (int i = 0; i < 100; i++)
        {
            double value = random.NextDouble();

            Assert.True(value >= 0.0 && value < 1.0);
        }
    }
}
