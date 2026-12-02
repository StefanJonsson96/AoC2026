namespace AdventOfCode2026.Day2;

public class Day2 : IDay
{
    public int Puzzle1()
    {
        var input = Helpers.GetDay2PuzzleInput("Day2/puzzle1.txt");
        var count = 0;
        var current = input.First();
        var isFirstLap = true;

        foreach (var c in input)
        {
            if (isFirstLap)
            {
                count += current switch
                {
                    'o' => 1,
                    'y' => 2,
                    'g' => 3,
                    'b' => 4,
                    'v' => 5,
                    'r' => 6,
                    _ => throw new FormatException("Check your input file.")
                };
                isFirstLap = false;
                continue;
            }
            
            var _ = current switch
            {
                'r' => c switch
                {
                    'o' => 1,
                    'y' => 2,
                    'g' => 3,
                    'b' => 4,
                    'v' => 5,
                    'r' => 6,
                    _ => throw new FormatException("Check your input file.")
                },
                'o' => c switch
                {
                    'y' => 1,
                    'g' => 2,
                    'b' => 3,
                    'v' => 4,
                    'r' => 5,
                    'o' => 6,
                    _ => throw new FormatException("Check your input file.")
                },
                'y' => c switch
                {
                    'g' => 1,
                    'b' => 2,
                    'v' => 3,
                    'r' => 4,
                    'o' => 5,
                    'y' => 6,
                    _ => throw new FormatException("Check your input file.")
                },
                'g' => c switch
                {
                    'b' => 1,
                    'v' => 2,
                    'r' => 3,
                    'o' => 4,
                    'y' => 5,
                    'g' => 6,
                    _ => throw new FormatException("Check your input file.")
                },
                'b' => c switch
                {
                    'v' => 1,
                    'r' => 2,
                    'o' => 3,
                    'y' => 4,
                    'g' => 5,
                    'b' => 6,  
                    _ => throw new FormatException("Check your input file.")
                },
                'v' => c switch
                {
                    'r' => 1,
                    'o' => 2,
                    'y' => 3,
                    'g' => 4,
                    'b' => 5,
                    'v' => 6,
                    _ => throw new FormatException("Check your input file.")
                },
                _ => throw new FormatException("Check your input file.")
            };
            
            current = c;
            count += _;
        }
        
        return count;
    }
    
    public int Puzzle2()
    {
        var input = Helpers.GetDay2PuzzleInput("Day2/puzzle1.txt");
        
        //TODO: Implement
        
        return -1;
    }
}