public class ElectricVehicle : TransportMode
{
    public double EnergyConsumptionPer100Km { get; protected set; }
    public double ElectricityPricePerKWh { get; protected set; }
    public double Co2GramsPerKWh { get; protected set; }

    public ElectricVehicle() 
        : base("Electric Vehicle", 50.0)
    {
        EnergyConsumptionPer100Km = 20.0;
        ElectricityPricePerKWh = 1.77;
        Co2GramsPerKWh = 46.0;
    }


    public override double CalculateCost(double distanceKm)
    {
        double energyUsed = (EnergyConsumptionPer100Km / 100) * distanceKm;
        return energyUsed * ElectricityPricePerKWh;
    }

    public override double CalculateEmissions(double distanceKm)
    {
        double energyUsed = (EnergyConsumptionPer100Km / 100) * distanceKm;
        return energyUsed * Co2GramsPerKWh;
    }

    public override string GetAssumptions()
    {
        return $"{Name}: Assumes an average speed of {AvgSpeed} km/h. Costs are based on electricity consumption and CO2 emissions are based on electricity generation.";
    }
}