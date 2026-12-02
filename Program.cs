foreach (var type in typeof(IDay).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
{
    var instance = Activator.CreateInstance(type);
    if (instance is IDay day)
    {
        Console.WriteLine($"{type.Name}: {day.Puzzle1()}");
        Console.WriteLine($"{type.Name}: {day.Puzzle2()}");
    }
}