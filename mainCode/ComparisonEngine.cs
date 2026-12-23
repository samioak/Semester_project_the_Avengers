
using System.Text.Json;
 
public class ComparisonEngine
{
    private const string FileName = "Data.json";
    private static readonly string FilePath = Path.GetFullPath(FileName);
 
    public List<ComparisonResult> Compare(List<TransportMode> transportModes, double distanceKm)
    {
        var results = new List<ComparisonResult>();
 
        foreach (var mode in transportModes)
        {
            results.Add(new ComparisonResult
            {
                TransportName = mode.Name,
                Cost = mode.CalculateCost(distanceKm),
                Emissions = mode.CalculateEmissions(distanceKm),
                TimeInMinutes = mode.CalculateTime(distanceKm)
            });
        }
 
        SaveRecord(new ComparisonRecord
        {
            Distance = distanceKm,
            Results = results
        });
 
        return results;
    }
 

    public List<ComparisonRecord> LoadRecords()
    {
        if (!File.Exists(FilePath))
            return new List<ComparisonRecord>();
 
        string existing = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(existing))
            return new List<ComparisonRecord>();
 
        return JsonSerializer.Deserialize<List<ComparisonRecord>>(existing) ?? new List<ComparisonRecord>();
    }
 
    private void SaveRecord(ComparisonRecord newRecord)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
 
        try
        {
            List<ComparisonRecord> records = LoadRecords();
            records.Add(newRecord);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(records, options));
            Console.WriteLine($"Saved data to: {FilePath}");
        }
        catch (JsonException)
        {
            Console.WriteLine("Could not save data: Data.json is not valid JSON. Fix or delete it and try again.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save data: {ex.Message}");
        }
    }
 
    public ComparisonResult GetRecommendation(List<ComparisonResult> results, string criteria)
    {
        return criteria switch
        {
            "Cost" => results.OrderBy(r => r.Cost).First(),
            "Emissions" => results.OrderBy(r => r.Emissions).First(),
            "Time" => results.OrderBy(r => r.TimeInMinutes).First(),
            _ => throw new ArgumentException("Criteria must be Cost, Emissions, or Time.", nameof(criteria))
        };
    }
}
 
public class ComparisonRecord
{
    public double Distance { get; set; }
    public List<ComparisonResult> Results { get; set; } = new();
}
 
public class ComparisonResult
{
    public string TransportName { get; set; } = string.Empty;
    public double Cost { get; set; }
    public double Emissions { get; set; }
    public double TimeInMinutes { get; set; }
}