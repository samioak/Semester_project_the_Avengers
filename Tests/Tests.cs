namespace Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void TestWalking()
    {
        Walking walk = new Walking();
        double distance = 5.0;

        double expectedCost = 0.0;
        double expectedEmissions = 0.0;
        double expectedTime = 60.0;

        double actualCost = walk.CalculateCost(distance);
        double actualEmissions = walk.CalculateEmissions(distance);
        double actualTime = walk.CalculateTime(distance);

        Assert.That(actualCost, Is.EqualTo(expectedCost));
        Assert.That(actualEmissions, Is.EqualTo(expectedEmissions));
        Assert.That(actualTime, Is.EqualTo(expectedTime));
    }
}
