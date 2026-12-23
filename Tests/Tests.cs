namespace UnitTests;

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

        string expectedName = "Walking";
        double expectedCost = 0.0;
        double expectedEmissions = 0.0;
        double expectedTime = 60.0; // 5 km / 5 km/h * 60 min

        string actualName = walk.Name;
        double actualCost = walk.CalculateCost(distance);
        double actualEmissions = walk.CalculateEmissions(distance);
        double actualTime = walk.CalculateTime(distance);

        Assert.That(actualName, Is.EqualTo(expectedName));
        Assert.That(actualCost, Is.EqualTo(expectedCost));
        Assert.That(actualEmissions, Is.EqualTo(expectedEmissions));
        Assert.That(actualTime, Is.EqualTo(expectedTime));
    }

    [Test]
    public void TestElectricVehicle()
    {
        ElectricVehicle elec = new ElectricVehicle();
        double distance = 100.0;

        string expectedName = "Electric Vehicle";
        double expectedCost = 35.4; // (20 kWh/100 km * 100 km) * 1.77 DKK/kWh
        double expectedEmissions = 920.0; // (20 kWh/100 km * 100 km) * 46 g/kWh
        double expectedTime = 120.0; // 100 km / 50 km/h * 60 min

        string actualName = elec.Name;
        double actualCost = elec.CalculateCost(distance);
        double actualEmissions = elec.CalculateEmissions(distance);
        double actualTime = elec.CalculateTime(distance);

        Assert.That(actualName, Is.EqualTo(expectedName));
        Assert.That(actualCost, Is.EqualTo(expectedCost));
        Assert.That(actualEmissions, Is.EqualTo(expectedEmissions));
        Assert.That(actualTime, Is.EqualTo(expectedTime));
    }

    [Test]
    public void TestPublicTransport()
    {
        PublicTransport publ = new PublicTransport();
        double distance = 21.0;

        string expectedName = "Public Transport";
        double expectedCost = 46.0; // ceil(21 km / 10 km) + 1 = 4 (46dkk for 4 zones)
        double expectedEmissions = 1113.0; // 53 g/km * 21 km
        double expectedTime = 31.5; // 21 km / 40 km/h * 60 min

        string actualName = publ.Name;
        double actualCost = publ.CalculateCost(distance);
        double actualEmissions = publ.CalculateEmissions(distance);
        double actualTime = publ.CalculateTime(distance);

        Assert.That(actualName, Is.EqualTo(expectedName));
        Assert.That(actualCost, Is.EqualTo(expectedCost));
        Assert.That(actualEmissions, Is.EqualTo(expectedEmissions));
        Assert.That(actualTime, Is.EqualTo(expectedTime));
    }
}


public class FuelVehicleTests
{
    private FuelVehicle _fuelVehicle;

    [SetUp]
    public void Setup()
    {
        // Runs before each test. Gives every test a fresh vehicle.
        _fuelVehicle = new FuelVehicle();
    }

    [Test]
    public void Name_NewFuelVehicle_ReturnsFuelVehicle()
    {
        // Act
        string result = _fuelVehicle.Name;

        // Assert
        Assert.That(result, Is.EqualTo("Fuel Vehicle"));
    }

    [Test]
    public void CalculateCost_TenKm_ReturnsCorrectCost()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _fuelVehicle.CalculateCost(distance);

        // Assert: 8 L/100km * 10 km * 15.37 DKK/L
        Assert.That(result, Is.EqualTo(12.296).Within(0.0001));
    }

    [Test]
    public void CalculateTime_TenKm_ReturnsTwelveMinutes()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _fuelVehicle.CalculateTime(distance);

        // Assert: 10 km / 50 km/h * 60 min
        Assert.That(result, Is.EqualTo(12).Within(0.0001));
    }

    [Test]
    public void CalculateEmissions_TenKm_ReturnsCorrectEmissions()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _fuelVehicle.CalculateEmissions(distance);

        // Assert: 8 L/100km * 10 km * 2300 g/L
        Assert.That(result, Is.EqualTo(1840).Within(0.0001));
    }
}

public class CyclingTests
{
    private Cycling _cycling;

    [SetUp]
    public void Setup()
    {
        _cycling = new Cycling();
    }

    [Test]
    public void Name_NewCycling_ReturnsCycling()
    {
        // Act
        string result = _cycling.Name;

        // Assert
        Assert.That(result, Is.EqualTo("Cycling"));
    }

    [Test]
    public void CalculateCost_TenKm_ReturnsZero()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _cycling.CalculateCost(distance);

        // Assert: Cycling has no cost.
        Assert.That(result, Is.EqualTo(0));
    }

    [Test]
    public void CalculateTime_TenKm_ReturnsCorrectTime()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _cycling.CalculateTime(distance);

        // Assert: 10 km / 16 km/h * 60 min
        Assert.That(result, Is.EqualTo(37.5).Within(0.0001));
    }

    [Test]
    public void CalculateEmissions_TenKm_ReturnsZero()
    {
        // Arrange
        double distance = 10;

        // Act
        double result = _cycling.CalculateEmissions(distance);

        // Assert: Cycling has no emissions.
        Assert.That(result, Is.EqualTo(0));
    }
}