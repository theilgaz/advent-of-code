var ids = File.ReadLines("input.txt")
    .GroupBy(int.Parse)
    .OrderByDescending(g => g.Count())
    .Select(g => (long)g.Key)
    .ToList();

Console.WriteLine(ids.Take(3).Aggregate((a, b) => a * b));
Console.WriteLine(ids.TakeLast(3).Aggregate((a, b) => a * b));
