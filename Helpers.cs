namespace AdventOfCode2026;

public static class Helpers
{
    public static int[] GetPuzzleInput(string fileName)
        => File.ReadAllText(fileName)
            .Split("\n")
            .Select(int.Parse)
            .ToArray();
}