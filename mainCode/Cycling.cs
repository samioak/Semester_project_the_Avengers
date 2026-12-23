public class Cycling : TransportMode
{
    public Cycling() : base("Cycling", 16.0) 
    {
    }

    public override double CalculateCost(double distanceKm) => 0;
    public override double CalculateEmissions(double distanceKm) => 0;

    public override string GetAssumptions() 
    { 
        return $"{Name}: Assumes an average speed of {AvgSpeed} km/h. Costs nothing and produces 0g of CO2 emissions."; 
    }
}