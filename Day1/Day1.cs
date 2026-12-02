namespace AdventOfCode2026.Day1;

public class Day1 : IDay
{
    public int Puzzle1()
    {
        var input = Helpers.GetDay1PuzzleInput("Day1/puzzle1.txt");
        
        var highestNumbers = input.GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .ToList();

        var multiplied = highestNumbers.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        return multiplied;
    }

    public int Puzzle2()
    {
        var input = Helpers.GetDay1PuzzleInput("Day1/puzzle1.txt");
        
        var lowestNumbers = input.GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3)
            .ToList();
        
        var multiplied = lowestNumbers.Select(x => x.Key).Aggregate((x, y) => x * y);
        
        return multiplied;
    }
}