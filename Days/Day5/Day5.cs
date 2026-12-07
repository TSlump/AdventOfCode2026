namespace AdventOfCode2026.Days.Day5;

public class Day5
{
    public static void Run()
    {
        List<string> lines = [];
        var filePath = "Days/Day5/part1.txt";

        if (File.Exists(filePath))
        {
            lines.AddRange(File.ReadLines(filePath));
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }

        var input = lines[0];
        var fullButtons =  input.Split(' ');
        
        List<string> buttons = [];
        buttons.AddRange(fullButtons.Select(button => 
            button.Remove(0, 1)).Select(cleanedButton => 
            cleanedButton.Remove(cleanedButton.Length - 1, 1)));

        RunPart1(buttons);
        RunPart2(buttons);
    }

    private static void RunPart1(List<string> buttons)
    {
        var debugging = true;
        var foundResults = new HashSet<long>();

        for (var i = 0; i < buttons.Count; i++)
        {
            for (var j = 0; j < buttons.Count; j++)
            {
                for (var k = 0; k < buttons.Count; k++)
                {
                    long display = 0;
                    
                    if (debugging) { Console.WriteLine($"Buttons: [{buttons[i]}] [{buttons[j]}] [{buttons[k]}]"); }
                    
                    display = ApplyButton(display, buttons[i]);
                    if (debugging) {Console.WriteLine($"[{buttons[i]}] -> Display: {display}");}
                    
                    display = ApplyButton(display, buttons[j]);
                    if (debugging) {Console.WriteLine($"[{buttons[j]}] -> Display: {display}");}
                    
                    display = ApplyButton(display, buttons[k]);
                    if (debugging) {Console.WriteLine($"[{buttons[k]}] -> Display: {display}");}
                    
                    foundResults.Add(display);
                }
            }
        }
        
        Console.WriteLine("Part1");
        Console.WriteLine($"Found results: {foundResults.Count}");

        long total = 0;
        foreach (var result in foundResults)
        {
            total += result;
        }
        
        Console.WriteLine($"Total results: {total}");
    }

    private static void RunPart2(List<string> buttons)
    {
        var debugging = true;
        var foundResults = new Dictionary<(long display, string button), long>();

        Queue<(long display, string button)> futureButtons = [];
        foreach (var button in buttons)
        {
            futureButtons.Enqueue((0, button));
        }

        while (futureButtons.Count > 0)
        {
            var (display, button) = futureButtons.Dequeue();

            if (foundResults.ContainsKey((display, button)))
            {
                continue;
            }
            
            var newDisplay = ApplyButton(display, button);
            foundResults.Add((display, button), newDisplay);

            if (newDisplay > 9999)
            {
                continue;
            }
            
            foreach (var buttonOption in buttons)
            {
                futureButtons.Enqueue((newDisplay, buttonOption));
            }
        }

        HashSet<long> results = [];
        foreach (var result in foundResults.Where(result => result.Value < 10000))
        {
            results.Add(result.Value);
        }

        var total = results.Sum();

        Console.WriteLine($"Part 2");
        Console.WriteLine($"Total results: {total}");
    }

    private static long ApplyButton(long display, string button)
    {
        switch (button)
        {
            case "oct":
                return long.Parse(Convert.ToString(display, 8));
            case "bksp":
                return display / 10;
        }

        if (long.TryParse(button, out var n))
        {
            return 10 * display + n;
        }

        switch (button[0])
        {
            case '*':
                return display * long.Parse(button[1..]);
            case '/':
                return display / long.Parse(button[1..]);
        }

        if (button.Contains("->"))
        {
            var displayString = display.ToString();
            var buttonNumbers = button.Split("->");
            
            displayString = displayString.Replace(buttonNumbers[0], buttonNumbers[1]);
            return long.Parse(displayString);
        }

        return display;
    }
}