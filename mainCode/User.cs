using System.Globalization;
using System.Text.Json;

public class User
{
    private class GoBackException : Exception { }
    private class GoToMenuException : Exception { }

    private static readonly object ConsoleLock = new();

    private readonly List<TransportMode> availableTransportModes;

    private readonly ComparisonEngine engine;

    public User()
    {
        availableTransportModes = new List<TransportMode>
        {
            new ElectricVehicle(),
            new FuelVehicle(),
            new PublicTransport(),
            new Cycling(),
            new Walking()
        };
        engine = new ComparisonEngine();
    }

    public void Start()
    {
        try
        {
            int step = 1;
            List<TransportMode> selected = new();
            List<ComparisonResult> results = new();

            while (true)
            {
                try
                {
                    switch (step)
                    {
                        case 1:
                            selected = SelectTransports();
                            step = 2;
                            break;

                        case 2:
                            double distance = GetValidDistance();
                            results = engine.Compare(selected, distance);
                            WriteLineSmart("Comparison Results:");
                            DisplayResults(results);
                            step = 3;
                            break;

                        case 3:
                            string criteria = GetCriteria();
                            ComparisonResult recommendation = engine.GetRecommendation(results, criteria);
                            WriteLineSmart("---------------------------");
                            WriteSmart($"Recommended Transport Mode based on {criteria}: ");
                            WriteLineSmart(recommendation.TransportName);
                            WriteLineSmart("(If two modes tie, the one you selected first is recommended.)");
                            WriteLineSmart("---------------------------");
                            DisplayAssumptions(selected);
                            step = 4;
                            break;

                        case 4:
                            AskMenuOrExit("Type 'm' for the main menu, 'b' to go back or 'x' to exit the program: ");
                            break;
                    }
                }
                catch (GoBackException)
                {
                    // The user typed 'b': go to the previous step
                    if (step > 1)
                        step--;
                    else
                        WriteLineSmart("Can't go back from here (returning to main menu...).");
                }
                catch (GoToMenuException)
                {
                    // The user typed 'm': go to the first step
                    WriteLineSmart("Returning to the main menu...");
                    step = 1;
                }
            }
        }
        catch (EndOfStreamException)
        {
            WriteLineSmart("Input was closed. Exiting the program.");
        }
    }

    private List<TransportMode> SelectTransports()
    {
        while (true)
        {
            WriteLineSmart("Available transport modes:");
            for (int i = 0; i < availableTransportModes.Count; i++)
            {
                WriteLineSmart($"{i + 1}. {availableTransportModes[i].Name}");
            }
            WriteSmart("Select at least 2 transport modes to compare, comma-separated\nOR\ntype 'Comparisons' to see past comparisons (x = exit): ");

            string input = ReadLineOrThrow();

            if (input.Trim().Equals("comparisons", StringComparison.OrdinalIgnoreCase))
            {
                DisplayPastComparisons();
                // Never returns: m goes back to the first step, x exits the program
                AskMenuOrExit("Type 'm' to go back to the main menu or 'x' to exit the program: ");
            }

            string[] choices = input.Split(',');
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

                selectedTransports.Add(availableTransportModes[selectedIndex - 1]);
            }

            if (isValid)
            {
                return selectedTransports;
            }

            WriteLineSmart("Invalid selection. Enter at least 2 different valid numbers separated by commas.");
            return ContinueOrExit(SelectTransports);
        }
    }

    private double GetValidDistance()
    {
        try
        {
            WriteSmart("Enter the distance in kilometers, use comma or dot only as decimal separator.(b = back, m = menu, x = exit): ");
            double distance = Convert.ToDouble(ReadLineOrThrow().Replace(',', '.'), CultureInfo.InvariantCulture);
            if (double.IsNaN(distance) || distance < 0 || distance > 100000)
            {
                WriteLineSmart("Invalid distance. Please enter a number between 0 and 100000.");
                return ContinueOrExit(GetValidDistance);
            }
            return distance;
        }
        catch (FormatException)
        {
            WriteLineSmart("Invalid input. Please enter a numeric value for distance.");
            return ContinueOrExit(GetValidDistance);
        }
    }

    private string GetCriteria()
    {
        WriteSmart("Select Cost, Emissions or Time for the criteria of your recommendation (b = back, m = menu, x = exit): ");
        string criteria = ReadLineOrThrow().Trim().ToLowerInvariant();
        switch (criteria)
        {
            case "cost": return "Cost";
            case "emissions": return "Emissions";
            case "time": return "Time";
        }

        WriteLineSmart("Invalid criteria. Please select either 'Cost', 'Emissions', or 'Time'.");
        return ContinueOrExit(GetCriteria);
    }

    private void DisplayResults(List<ComparisonResult> results)
    {
        foreach (var result in results)
        {
            WriteLineSmart($"Transport Mode: {result.TransportName}");
            WriteLineSmart($"Time: {result.TimeInMinutes:F2} minutes");
            WriteLineSmart($"Cost: {result.Cost:F2} dkk");
            WriteLineSmart($"Emissions: {result.Emissions:F2} g CO2");
            WriteLineSmart("---------------------------");
        }
    }

    private void DisplayAssumptions(List<TransportMode> selectedTransports)
    {
        foreach (var transport in selectedTransports)
        {
            WriteLineSmart($"Assumptions for {transport.Name}:");
            WriteLineSmart(transport.GetAssumptions());
            WriteLineSmart("---------------------------");
        }
    }

    private void DisplayPastComparisons()
    {
        List<ComparisonRecord> records;
        try
        {
            records = engine.LoadRecords();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            WriteLineSmart("Error: could not read past comparisons from Data.json. Fix or delete the file and try again.");
            return;
        }

        WriteLineSmart("Past comparisons:");
        if (records.Count == 0)
        {
            WriteLineSmart("No past comparisons saved yet.");
            return;
        }

        for (int i = 0; i < records.Count; i++)
        {
            WriteLineSmart($"Comparison {i + 1} (distance: {records[i].Distance} km)");
            WriteLineSmart("---------------------------");
            DisplayResults(records[i].Results);
            WriteLineSmart("");
        }
    }

    private void AskMenuOrExit(string prompt)
    {
        while (true)
        {
            WriteSmart(prompt);
            ReadLineOrThrow(); // handles m, b and x, so anything it returns is invalid
            WriteLineSmart("Invalid input. Please type 'm' for Menu, 'b' for Back or 'x' for Exit.");
        }
    }

    private static T ContinueOrExit<T>(Func<T> currentFunction)
    {
        while (true)
        {
            WriteSmart("Type 'c' to continue (b = back, m = menu, x = exit): ");
            string response = ReadLineOrThrow().Trim().ToLower();

            if (response == "c")
                return currentFunction();      // run the function again

            WriteLineSmart("Invalid input. Please enter 'c', 'b', 'm' or 'x'.");
        }
    }

    // All input goes through here, so b, m and x work at every prompt
    private static string ReadLineOrThrow()
    {
        string? line = Console.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("Input was closed.");
        }

        switch (line.Trim().ToLower())
        {
            case "b":
                throw new GoBackException();
            case "m":
                throw new GoToMenuException();
            case "x":
                WriteLineSmart("Exiting the program. Goodbye!");
                Environment.Exit(0);
                break;
        }

        return line;
    }

    private static void WriteSmart(string? message)
    {
        WriteInternal(message, newLine: false);
    }

    private static void WriteLineSmart(string? message)
    {
        WriteInternal(message, newLine: true);
    }

    private static void WriteInternal(string? message, bool newLine)
    {
        ConsoleColor color = GetColorForMessage(message);

        lock (ConsoleLock)
        {
            ConsoleColor prevFg = Console.ForegroundColor;
            Console.ForegroundColor = color;
            if (newLine)
                Console.WriteLine(message);
            else
                Console.Write(message);
            Console.ForegroundColor = prevFg;
        }
    }

    private static ConsoleColor GetColorForMessage(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return ConsoleColor.White;

        if (message.Contains("error", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("invalid", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("can't go back", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("cannot be negative", StringComparison.OrdinalIgnoreCase))
            return ConsoleColor.DarkRed;

        if (message.TrimEnd().EndsWith(':'))
            return ConsoleColor.Green;

        return ConsoleColor.White;
    }
}