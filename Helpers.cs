namespace AdventOfCode2026;

public static class Helpers
{
    public static int[] GetDay1PuzzleInput(string fileName)
        => File.ReadAllText(fileName)
            .Split("\n")
            .Select(int.Parse)
            .ToArray();

    public static char[] GetDay2PuzzleInput(string fileName)
        => File.ReadAllText(fileName)
            .ToCharArray();
}