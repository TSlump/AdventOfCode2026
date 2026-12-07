namespace AdventOfCode2026.Days.Day4;

public class Day4
{
    public static void Run()
    {
        List<string> lines = [];
        var filePath = "Days/Day4/part1.txt";

        if (File.Exists(filePath))
        {
            lines.AddRange(File.ReadLines(filePath));
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }

        var total = 0;

        foreach (var line in lines)
        {
            var instructions = FindOptimalInstructions(line, false);
            total += instructions.Length;
        }
        
        Console.WriteLine($"Total instructions: {total}");
        Console.WriteLine("");

        var totalString = lines.Aggregate("", (current, line) => current + line);
        var totalInstructions = FindOptimalInstructions(totalString, false);
        Console.WriteLine($"Ultimate total instructions: {totalInstructions}");
        Console.WriteLine($"Ultimate total instructions length: {totalInstructions.Length}");
        
    }

    private static string FindOptimalInstructions(string barcode, bool debugging = false)
    {
        Console.WriteLine($"Barcode: {barcode}");
        
        for (var instructionsLength = 1; instructionsLength <= barcode.Length; instructionsLength++)
        {
            var instructions = string.Concat(Enumerable.Repeat("?", instructionsLength));
            
            if (debugging) { Console.WriteLine($"Barcode length: {barcode.Length}"); }
            if (debugging) { Console.WriteLine($"Instructions length: {instructionsLength}"); }
            if (debugging) { Console.WriteLine($"Div: {barcode.Length / instructionsLength}"); }

            var valid = true;
            
            for (var i = 0; i < barcode.Length / instructionsLength + 1; i++)
            {
                if (debugging) { Console.WriteLine(instructions); }
                
                var barcodeSubstring = barcode.Substring(i * instructionsLength, Math.Min(instructionsLength,barcode.Length - (i * instructionsLength)));
                
                if (debugging) { Console.WriteLine($"barcode substring: {barcodeSubstring}"); }

                for (var j = 0; j < barcodeSubstring.Length; j++)
                {
                    if (barcodeSubstring[j] == '?')
                    {
                        continue;
                    }

                    if (instructions[j] == '?')
                    {
                        instructions = ReplaceAt(instructions, j, barcodeSubstring[j]);
                        
                        if (debugging) { Console.WriteLine(instructions); }
                        
                        continue;
                    }

                    if (instructions[j] != barcodeSubstring[j])
                    {
                        if (debugging) { Console.WriteLine("Not valid instruction"); }
                        
                        valid = false;
                        
                        break;
                    }
                }

                if (!valid)
                {
                    break;
                }
            }

            if (valid)
            {
                Console.WriteLine($"Instructions: {instructions}");
                return instructions;
            }
        }

        return "not found";
    }
    
    private static string ReplaceAt(string input, int index, char newChar)
    {
        ArgumentNullException.ThrowIfNull(input);

        var chars = input.ToCharArray();
        chars[index] = newChar;
        return new string(chars);
    }

}