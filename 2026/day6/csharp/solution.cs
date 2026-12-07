Dictionary<int, List<int>> wires = ReadWiring(args.Length > 0 ? args[0] : "input.txt");
int[,] grid = Unfold(wires);

Dictionary<int, (int X, int Y)> targets = new Dictionary<int, (int X, int Y)>
{
    [1] = (47, 30),
    [2] = (29, 59),
    [3] = (56, 35),
};

int size = grid.GetLength(0);
int middle = grid[size / 2, size / 2];
(int X, int Y) light2026 = PlaceLight(grid, targets, 2026);

Console.WriteLine(middle);
Console.WriteLine($"{light2026.X},{light2026.Y}");

static Dictionary<int, List<int>> ReadWiring(string path)
{
    Dictionary<int, List<int>> wires = new Dictionary<int, List<int>>();

    foreach (string line in File.ReadAllLines(path))
    {
        if (line == "") continue;

        string[] parts = line.Split('-');
        int light = int.Parse(parts[0]);

        foreach (string other in parts[1].Split(','))
        {
            AddWire(wires, light, int.Parse(other));
        }
    }

    return wires;
}

static void AddWire(Dictionary<int, List<int>> wires, int a, int b)
{
    if (!wires.ContainsKey(a)) wires[a] = new List<int>();
    if (!wires.ContainsKey(b)) wires[b] = new List<int>();

    if (!wires[a].Contains(b)) wires[a].Add(b);
    if (!wires[b].Contains(a)) wires[b].Add(a);
}

static int[,] Unfold(Dictionary<int, List<int>> wires)
{
    int size = (int)Math.Sqrt(wires.Count);
    int[,] grid = new int[size, size];
    HashSet<int> placed = new HashSet<int>();

    int corner = wires.Keys.First(light => wires[light].Count == 2);
    grid[0, 0] = corner;
    placed.Add(corner);

    for (int col = 1; col < size; col++)
    {
        int left = grid[0, col - 1];
        int next = wires[left].First(light => !placed.Contains(light) && wires[light].Count < 4);

        grid[0, col] = next;
        placed.Add(next);
    }

    for (int row = 1; row < size; row++)
    {
        for (int col = 0; col < size; col++)
        {
            int above = grid[row - 1, col];
            int below = wires[above].First(light => !placed.Contains(light));

            grid[row, col] = below;
            placed.Add(below);
        }
    }

    return grid;
}

static (int X, int Y) PlaceLight(int[,] grid, Dictionary<int, (int X, int Y)> targets, int id)
{
    for (int turn = 0; turn < 8; turn++)
    {
        if (turn == 4) grid = Flip(grid);

        (int row1, int col1) = Find(grid, 1);
        bool fits = true;

        foreach (int check in new[] { 2, 3 })
        {
            (int row, int col) = Find(grid, check);

            if (col - col1 != targets[check].X - targets[1].X) fits = false;
            if (row - row1 != targets[check].Y - targets[1].Y) fits = false;
        }

        if (fits)
        {
            (int row, int col) = Find(grid, id);
            return (targets[1].X + col - col1, targets[1].Y + row - row1);
        }

        grid = Rotate(grid);
    }

    throw new Exception("No way fits the targets");
}

static (int Row, int Col) Find(int[,] grid, int light)
{
    int size = grid.GetLength(0);

    for (int row = 0; row < size; row++)
    {
        for (int col = 0; col < size; col++)
        {
            if (grid[row, col] == light) return (row, col);
        }
    }

    throw new Exception($"Light {light} is not on the grid");
}

static int[,] Rotate(int[,] grid)
{
    int size = grid.GetLength(0);
    int[,] turned = new int[size, size];

    for (int row = 0; row < size; row++)
    {
        for (int col = 0; col < size; col++)
        {
            turned[col, size - 1 - row] = grid[row, col];
        }
    }

    return turned;
}

static int[,] Flip(int[,] grid)
{
    int size = grid.GetLength(0);
    int[,] flipped = new int[size, size];

    for (int row = 0; row < size; row++)
    {
        for (int col = 0; col < size; col++)
        {
            flipped[row, size - 1 - col] = grid[row, col];
        }
    }

    return flipped;
}
