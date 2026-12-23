public class PublicTransport : TransportMode
{
    private const double EstimatedCo2GramsPerKm = 53.0;
    private const double EstimatedKmPerZone = 10.0;
    private const int MinimumFareZones = 2;
    private const int MaximumFareZones = 26;

    private static readonly double[] AdultSingleTicketPriceByZone =
    {
        0, 26, 26, 36, 46, 56, 66, 76, 86, 96,
        106, 116, 126, 136, 146, 156, 166, 176, 186, 196,
        206, 216, 226, 236, 246, 256, 266
    };

    public PublicTransport() : base("Public Transport", 40.0)
    {
    }

    public override double CalculateCost(double distanceKm)
    {
         if (distanceKm == 0)
        return 0;
        
        int estimatedZones = Math.Clamp(
            (int)Math.Ceiling(distanceKm / EstimatedKmPerZone) + 1,
            MinimumFareZones,
            MaximumFareZones);
        return AdultSingleTicketPriceByZone[estimatedZones];
    }

    public override double CalculateEmissions(double distanceKm)
    {
        return EstimatedCo2GramsPerKm * distanceKm;
    }

    public override string GetAssumptions()
    {
        return $"{Name}: Assumes an average speed of {AvgSpeed} km/h. The adult single-ticket fare uses Sydtrafik's fare table for Sønderborg, estimating 2 zones minimum plus 1 zone per 10 km. CO2 emissions are estimated at {EstimatedCo2GramsPerKm} g per kilometer.";
    }
}
