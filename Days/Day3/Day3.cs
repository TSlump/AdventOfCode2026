namespace AdventOfCode2026.Days.Day3;

public class Day3
{
    public static void Run()
    {
        FindSquares("example");
        FindSquares("example2");
        FindSquares("example3");
        FindSquares("example4");
        FindSquares("example5");
        FindSquares("example6");
        FindSquares("example7");
        FindSquares("example8");
        FindSquares("example9");
        FindSquares("example10");
        FindSquares("part1");
        FindSquares("example11", true);
        FindSquares("example12", true);
        FindSquares("example13");
        FindSquares("example14");
        FindSquares("example15");
        FindSquares("example16");
        FindSquares("example17");
        FindSquares("example18");
    }
    
    private static void FindSquares(string fileName, bool debugging = false)
    {
        List<string> lines = [];
        var filePath = $"Days/Day3/{fileName}.txt";

        if (File.Exists(filePath))
        {
            lines.AddRange(File.ReadLines(filePath));
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }
        
        var grid = new char[lines.Count, lines[0].Length];

        for (var i = 0; i < lines.Count; i++)
        {
            for (var j = 0; j < lines[i].Length; j++)
            {
                grid[i, j] = lines[i][j];
            }
        }

        var totalSquares = 0;

        for (var i = 0; i < grid.GetLength(0); i++)
        {
            for (var j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] != '#')
                {
                    continue;
                }
                
                // Tree -> look down for another tree
                for (var column = i + 1; column < grid.GetLength(0); column++)
                {
                    if (grid[column, j] == '#')
                    {
                        // Check right side for a full square

                        var r1 = '.';
                        var r2 = '.';

                        try
                        {
                            r1 = grid[i, j + (column - i)];
                            r2 = grid[column, j + (column - i)];
                        }
                        catch (Exception)
                        {
                            // Ignore
                        }
                        
                        if (r1 == '#' && r2 == '#')
                        {
                            totalSquares++;
                        }
                    }
                }
            }
        }
        
        Console.WriteLine($"{fileName}:");
        Console.WriteLine($"Part1: Total squares = {totalSquares}");
        
        totalSquares = 0;
        
        for (var i = 0; i < grid.GetLength(0); i++)
        {
            for (var j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] != '#')
                {
                    continue;
                }
                
                if (debugging){ Console.WriteLine($"Tree found at {i}, {j}"); }
                
                // Tree -> look down/left for another tree
                for (var row = i + 1; row < grid.GetLength(0); row++)
                {
                    for (var column = 0; column <= j; column++)
                    {
                        if (grid[row, column] == '#')
                        {
                            if (debugging){ Console.WriteLine($"Potential corner tree found at {row}, {column}"); }
                            
                            // Check right side for a full square

                            var r1 = '.';
                            var r2 = '.';
                            
                            if (debugging) { Console.WriteLine($"Searching for corner at {i + (j - column)}, {j + (row - i)}"); }

                            try
                            {
                                r1 = grid[i + (j - column), j + (row - i)];
                                r2 = grid[row + (j - column), column + (row - i)];
                            }
                            catch (Exception)
                            {
                                // Ignore
                            }
                            
                            if (debugging) { Console.WriteLine($"Searching for corner at {i + (j - column)}, {j + (row - i)}, found {r1}"); }
                            if (debugging) { Console.WriteLine($"Searching for corner at {row + (j - column)}, {j + (row - i)}, found {r1}"); }
                        
                            if (r1 == '#' && r2 == '#')
                            {
                                totalSquares++;
                            }
                        }   
                    }
                }
            }
        }
        
        Console.WriteLine($"Part2: Total squares = {totalSquares}");
        Console.WriteLine("");
    }
}