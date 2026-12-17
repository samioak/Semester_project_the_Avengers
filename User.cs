using System.Globalization;

public class User
{
    private class GoBackException : Exception { }
    private class GoToMenuException : Exception { }

    private static readonly object ConsoleLock = new();

    private readonly List<string> availableTransportModes;

    private readonly ComparisonEngine engine;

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
            bool running = true;
            int step = 1;
            List<TransportMode> selected = new();
            List<ComparisonResult> results = new();

            while (running)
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
                            double distance = Get_Valid_Distance();
                            results = engine.Compare(selected, distance);
                            Displayresults(results);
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
                            DisplayAssumpitions(selected);
                            step = 4;
                            break;

                        case 4:
                            running = AskMenuOrExit();
                            step = 1;
                            break;
                    }
                }
                catch (GoBackException)
                {
                    // The user typed 'b': go to the previous step
                    if (step > 1)
                        step--;
                    else
                        WriteLineSmart("Can't go back from here.");
                }
                catch (GoToMenuException)
                {
                    // The user typed 'm': go to the first step
                    WriteLineSmart("Returning to the main menu...");
                    step = 1;
                }
            }
            WriteLineSmart("Exiting the program. Goodbye!");
        }
        catch (EndOfStreamException)
        {
            WriteLineSmart("Input was closed. Exiting the program.");
        }
    }

    private bool AskMenuOrExit()
    {
        while (true)
        {
            WriteSmart("Type 'm' for the main menu, 'b' to go back or 'x' to exit the program: ");
            string input = ReadLineOrThrow().Trim();

            if (input.Equals("m", StringComparison.OrdinalIgnoreCase))
                return true;

            if (input.Equals("x", StringComparison.OrdinalIgnoreCase))
                return false;

            WriteLineSmart("Invalid input. Please type 'm' for Menu, 'b' for Back or 'x' for Exit.");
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

    private double Get_Valid_Distance()
    {
        try
        {
            WriteSmart("Enter the distance in kilometers (b = back, m = menu, x = exit): ");
            double distance = Convert.ToDouble(ReadLineOrThrow().Replace(',', '.'), CultureInfo.InvariantCulture);
            if (distance < 0)
            {
                WriteLineSmart("Distance cannot be negative. Please enter a valid distance.");
                return ContinueOrExit(Get_Valid_Distance);
            }
            return distance;
        }
        catch (FormatException)
        {
            WriteLineSmart("Invalid input. Please enter a numeric value for distance.");
            return ContinueOrExit(Get_Valid_Distance);
        }
    }

    private List<TransportMode> SelectTransports()
    {
        while (true)
        {
            WriteLineSmart("Available transport modes:");
            for (int i = 0; i < availableTransportModes.Count; i++)
            {
                WriteLineSmart($"{i + 1}. {availableTransportModes[i]}");
            }
            WriteSmart("Select at least 2 transport modes to compare, comma-separated (x = exit): ");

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

            WriteLineSmart("Invalid selection. Enter at least 2 different valid numbers separated by commas.");
            return ContinueOrExit(SelectTransports);
        }
    }

    private void Displayresults(List<ComparisonResult> results)
    {
        WriteLineSmart("Comparison Results:");
        foreach (var result in results)
        {
            WriteLineSmart($"Transport Mode: {result.TransportName}");
            WriteLineSmart($"Time: {result.TimeInMinutes:F2} minutes");
            WriteLineSmart($"Cost: {result.Cost:F2} dkk");
            WriteLineSmart($"Emissions: {result.Emissions:F2} g CO2");
            WriteLineSmart("---------------------------");
        }
    }

    public string GetCriteria()
    {
        WriteSmart("Select Cost, Emissions or Time for the criteria of ur reccomendation (b = back, m = menu, x = exit): ");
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

    private void DisplayAssumpitions(List<TransportMode> selectedTransports)
    {
        foreach (var transport in selectedTransports)
        {
            WriteLineSmart($"Assumptions for {transport.Name}:");
            WriteLineSmart(transport.GetAssumptions());
            WriteLineSmart("---------------------------");
        }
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
}