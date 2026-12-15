using System.Text.Json;

public class ComparisonEngine
{
    private const string FileName = "Data.json";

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

    private void SaveRecord(ComparisonRecord newRecord)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };

        try
        {
            string path = Path.GetFullPath(FileName);
            List<ComparisonRecord> records = new();

            if (File.Exists(path))
            {
                string existing = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(existing))
                {
                    try
                    {
                        
                        records = JsonSerializer.Deserialize<List<ComparisonRecord>>(existing) ?? new();
                    }
                    catch (JsonException)
                    {
                        try
                        {
                            
                            var old = JsonSerializer.Deserialize<ComparisonRecord>(existing);
                            if (old != null) records.Add(old);
                        }
                        catch (JsonException)
                        {
                            
                            Console.WriteLine("Could not save data: Data.json is not valid JSON. Fix or delete it and try again.");
                            return;
                        }
                    }
                }
            }

            records.Add(newRecord);
            File.WriteAllText(path, JsonSerializer.Serialize(records, options));
            Console.WriteLine($"Saved data to: {path}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not save data: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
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
