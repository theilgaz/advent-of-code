Dictionary<int, List<int>> neighbors = ReadWiring(args.Length > 0 ? args[0] : "input.txt");

int middle = FindMiddle(neighbors);

Console.WriteLine(middle);

// Each line like "5-7,6,2" means three wires: 5-7, 5-6 and 5-2
static Dictionary<int, List<int>> ReadWiring(string path)
{
    Dictionary<int, List<int>> neighbors = new Dictionary<int, List<int>>();

    foreach (string line in File.ReadAllLines(path))
    {
        if (line == "") continue;

        string[] parts = line.Split('-');
        int light = int.Parse(parts[0]);

        foreach (string other in parts[1].Split(','))
        {
            AddWire(neighbors, light, int.Parse(other));
        }
    }

    return neighbors;
}

// A wire connects two lights, so we save it for both of them
static void AddWire(Dictionary<int, List<int>> neighbors, int a, int b)
{
    if (!neighbors.ContainsKey(a)) neighbors[a] = new List<int>();
    if (!neighbors.ContainsKey(b)) neighbors[b] = new List<int>();

    if (!neighbors[a].Contains(b)) neighbors[a].Add(b);
    if (!neighbors[b].Contains(a)) neighbors[b].Add(a);
}

// Remove the outside ring until one light is left. That light is the middle one.
static int FindMiddle(Dictionary<int, List<int>> neighbors)
{
    while (neighbors.Count > 1)
    {
        List<int> ring = FindOuterRing(neighbors);
        RemoveLights(neighbors, ring);
    }

    return neighbors.Keys.First();
}

// Corners: 2 wires
// Edges:   3 wires
// Middle:  4 wires
// Less than 4 wires means the light is on the outside.
static List<int> FindOuterRing(Dictionary<int, List<int>> neighbors)
{
    List<int> ring = new List<int>();

    foreach (int light in neighbors.Keys)
    {
        if (neighbors[light].Count < 4)
        {
            ring.Add(light);
        }
    }

    return ring;
}

// The next ring loses wires here, so it becomes the new outside ring.
static void RemoveLights(Dictionary<int, List<int>> neighbors, List<int> lights)
{
    foreach (int light in lights)
    {
        foreach (int neighbor in neighbors[light])
        {
            if (neighbors.ContainsKey(neighbor))
            {
                neighbors[neighbor].Remove(light);
            }
        }

        neighbors.Remove(light);
    }
}
