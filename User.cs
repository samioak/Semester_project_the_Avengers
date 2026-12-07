
public class User
{
    private readonly List<string> availableTransportModes;
    private ComparisonEngine engine;

    public User()
    {
        availableTransportModes = new List<string>
        {
            "Electric Vehicle",
            "Fuel Vehicle",
            "Public Transport",
            "Cycling",
            "Walking"
        };
        engine = new ComparisonEngine();
    }
   public void Start()
{
    try
    {
        List<TransportMode> selected = SelectTransports();
        double distance = Get_Valid_Distance();
        List<ComparisonResult> results = engine.Compare(selected, distance);
        Displayresults(results);

        string criteria = GetCriteria();
        ComparisonResult recommendation = engine.GetRecommendation(results, criteria);
        Console.WriteLine($"Recommended Transport Mode based on {criteria}: {recommendation.TransportName}");
        Console.WriteLine("(If two modes tie, the one you selected first is recommended.)");
        DisplayAssumpitions(selected);
    }
    catch (EndOfStreamException)
    {
        Console.WriteLine("Input was closed. Exiting the program.");
    }
}

private static string ReadLineOrThrow()
{
    string? line = Console.ReadLine();
    if (line is null)
    {
        throw new EndOfStreamException("Input was closed.");
    }
    return line;
}
    private double Get_Valid_Distance()
    {
        try
        {
            Console.WriteLine("Enter the distance in kilometers: ");
            double distance = Convert.ToDouble(Console.ReadLine());
            if (distance < 0)
              {
                Console.WriteLine("Distance cannot be negative. Please enter a valid distance.");
                return Get_Valid_Distance();
              } 
            return distance;
            
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a numeric value for distance.");
            return Get_Valid_Distance();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            return Get_Valid_Distance();
        }
    }

    private List<TransportMode> SelectTransports()
    {
        while (true)
        {
            Console.WriteLine("Select at least 2 transport modes to compare (comma-separated):");
            for (int i = 0; i < availableTransportModes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableTransportModes[i]}");
            }

            string[] choices = ReadLineOrThrow().Split(',');
            var selectedTransports = new List<TransportMode>();
            var selectedIndices = new HashSet<int>();
            bool isValid = choices.Length >= 2;

            foreach (string choice in choices)
            {
                if (!int.TryParse(choice.Trim(), out int selectedIndex) ||
                    selectedIndex < 1 ||
                    selectedIndex > availableTransportModes.Count ||
                    !selectedIndices.Add(selectedIndex))
                {
                    isValid = false;
                    break;
                }

                TransportMode chosenMode = selectedIndex switch
                {
                    1 => new ElectricVehicle(),
                    2 => new FuelVehicle(),
                    3 => new PublicTransport(),
                    4 => new Cycling(),
                    5 => new Walking(),
                    _ => throw new InvalidOperationException("Unknown transport mode.")
                };
                selectedTransports.Add(chosenMode);
            }

            if (isValid)
            {
                return selectedTransports;
            }

            Console.WriteLine("Invalid selection. Enter at least 2 different valid numbers separated by commas.");
        }
    }


    private void Displayresults(List<ComparisonResult> results) 
    {
        Console.WriteLine("Comparison Results:");
        foreach (var result in results)
        {
            Console.WriteLine($"Transport Mode: {result.TransportName}");
            Console.WriteLine($"Time: {result.TimeInMinutes:F2} minutes");
            Console.WriteLine($"Cost: {result.Cost:F2} dkk");
            Console.WriteLine($"Emissions: {result.Emissions:F2} g CO2");
            Console.WriteLine("---------------------------");
        }
    }

    public string GetCriteria()
    {
        while (true)
        {
            Console.WriteLine("Select criteria for recommendation (Cost, Emissions, Time):");
            string? criteria = ReadLineOrThrow().Trim();
            if (criteria == "Cost" || criteria == "Emissions" || criteria == "Time")
            {
                return criteria;
            }

            Console.WriteLine("Invalid criteria. Please select either 'Cost', 'Emissions', or 'Time'.");
        }
    }


    private void DisplayAssumpitions(List<TransportMode> selectedTransports)
    {
      
        foreach (var transport in selectedTransports)
        {
            Console.WriteLine($"Assumptions for {transport.Name}:");
            Console.WriteLine(transport.GetAssumptions());
            Console.WriteLine("---------------------------");
        }
    }

}
