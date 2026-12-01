namespace AdventOfCode2026.Days.Day1;

public class Day1
{
    public static void Run()
    {
        List<string> ids = [];
        var filePath = "Days/Day1/part1.txt";
            
        if (File.Exists(filePath))
        {
            ids.AddRange(File.ReadLines(filePath));
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }

        var idDict = new Dictionary<string, int>();
        
        foreach (var id in ids.Where(id => !idDict.TryAdd(id, 0)))
        {
            idDict[id]++;
        }

        idDict = idDict.OrderByDescending(x => x.Value).ToDictionary();

        var first = Convert.ToInt32(idDict.ElementAt(0).Key);
        var second = Convert.ToInt32(idDict.ElementAt(1).Key);
        var third = Convert.ToInt32(idDict.ElementAt(2).Key);

        var answer =  first * second * third;
        Console.WriteLine($"Top values: {first}, {second}, {third}");
        Console.WriteLine($"Part 1 answer: {answer}");
        Console.WriteLine("");

        var idsCount = idDict.Count;

        var last = Convert.ToInt32(idDict.ElementAt(idsCount-1).Key);
        var secondLast = Convert.ToInt32(idDict.ElementAt(idsCount-2).Key);
        var thirdLast = Convert.ToInt32(idDict.ElementAt(idsCount-3).Key);

        var answer2 =  last * secondLast * thirdLast;
        Console.WriteLine($"Bottom values: {last}, {secondLast}, {thirdLast}");
        Console.WriteLine($"Part 2 answer: {answer2}");
    }

}