string[] lines = File.ReadAllLines(args.Length > 0 ? args[0] : "input.txt");
Dictionary<string, (int X, int Y)> locations = new Dictionary<string, (int X, int Y)>();

int round = 0;

while (!locations.ContainsKey("SHOVEL"))
{
    round++;
    bool foundSomething = false;

    foreach (string line in lines)
    {
        if (line == "") continue;

        string[] words = line.Split(' ');
        string name = words[0];

        if (locations.ContainsKey(name)) continue;

        if (words[2] == "at")
        {
            locations[name] = ReadNumbers(words[3]);
            foundSomething = true;
        }
        else if (words[2] == "between")
        {
            string first = words[3];
            string second = words[5];

            if (locations.ContainsKey(first) && locations.ContainsKey(second))
            {
                int x = (locations[first].X + locations[second].X) / 2;
                int y = (locations[first].Y + locations[second].Y) / 2;
                locations[name] = (x, y);
                foundSomething = true;
            }
        }
        else
        {
            string from = words[4];

            if (locations.ContainsKey(from))
            {
                (int dx, int dy) = ReadNumbers(words[2]);
                locations[name] = (locations[from].X + dx, locations[from].Y + dy);
                foundSomething = true;
            }
        }
    }

    if (!foundSomething)
    {
        Console.WriteLine($"Stuck after {round} rounds, no shovel :(");
        return;
    }
}

Console.WriteLine($"{locations["SHOVEL"].X},{locations["SHOVEL"].Y}");

static (int, int) ReadNumbers(string text)
{
    string[] parts = text.Split(',');
    return (int.Parse(parts[0]), int.Parse(parts[1]));
}
