namespace AdventOfCode2026.Days.Day2;

public class Day2
{
    public static void Run()
    {
        List<string> programs = [];
        var filePath = "Days/Day2/part1.txt";

        if (File.Exists(filePath))
        {
            programs.AddRange(File.ReadLines(filePath));
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }

        foreach (var program in programs)
        {
            var distance = CalculateDistance("r" + program);
            
            Console.WriteLine("Distance: " + distance);

            var rearrangedProgram = RearrangeProgram(program);
            Console.WriteLine("Rearranged: " + rearrangedProgram);
            
            var maxDistance = CalculateDistance(rearrangedProgram);
            
            Console.WriteLine("Max distance: " + maxDistance);
            Console.WriteLine("");
        }
    }

    private static long CalculateDistance(string program)
    {
        long totalDistance = 0;
        
        for (var i = 0; i < program.Length - 1; i++)
        {
            var current= GetNumericEquivalent(program[i]);
            var next= GetNumericEquivalent(program[i + 1]);

            var distance = ((next - current) % 6 + 6) % 6;

            if (distance == 0)
            {
                distance = 6;
            }
            
            totalDistance += distance;
        }

        return totalDistance;
    }

    private static string RearrangeProgram(string program)
    {
        var dict = new Dictionary<char, int>
        {
            { 'r', 0 },
            { 'o', 0 },
            { 'y', 0 },
            { 'g', 0 },
            { 'b', 0 },
            { 'v', 1 }
        };

        foreach (var c in program)
        {
            dict[c]++;
        }

        var arrangedProgram = string.Concat(Enumerable.Repeat("r", dict['r']))
                              + string.Concat(Enumerable.Repeat("v", dict['v']))
                              + string.Concat(Enumerable.Repeat("b", dict['b']))
                              + string.Concat(Enumerable.Repeat("g", dict['g']))
                              + string.Concat(Enumerable.Repeat("y", dict['y']))
                              + string.Concat(Enumerable.Repeat("o", dict['o']));
        
        return arrangedProgram;
    }

    private static int GetNumericEquivalent(char c) => c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
    };
}