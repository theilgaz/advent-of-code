// read the map and skip the emtpy lines
var grid = File.ReadAllLines(args.Length > 0 ? args[0] : "input.txt")
    .Where(line => line.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;
bool Tree(int r, int c) => grid[r][c] == '#';

int count = 0;
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        // there must be a tree in the top left corner
        if (!Tree(r, c)) continue;

        // try every size until we reach the edge of map
        for (int s = 1; r + s < rows && c + s < cols; s++)
        {
            // check the other three corners
            if (Tree(r, c + s) && Tree(r + s, c) && Tree(r + s, c + s))
                count++;
        }
    }
}

Console.WriteLine(count);

// part 2
// now squares can be rotated, so first we colect all the trees
var trees = new List<(int r, int c)>();
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (Tree(r, c)) trees.Add((r, c));
    }
}

// same as Tree, but it doesnt crash if we are outside the map
bool TreeSafe(int r, int c)
{
    if (r < 0 || r >= rows || c < 0 || c >= cols) return false;
    return Tree(r, c);
}

int count2 = 0;
for (int i = 0; i < trees.Count; i++)
{
    for (int j = 0; j < trees.Count; j++)
    {
        if (i == j) continue;

        // we think a -> b is one side of a square
        var a = trees[i];
        var b = trees[j];
        int dr = b.r - a.r;
        int dc = b.c - a.c;

        // if we rotate this side 90 degree, we get the other two corners
        int r3 = b.r - dc;
        int c3 = b.c + dr;
        int r4 = a.r - dc;
        int c4 = a.c + dr;

        if (TreeSafe(r3, c3) && TreeSafe(r4, c4))
            count2++;
    }
}

// we find every square 4 times (once for each side), so we devide by 4
Console.WriteLine(count2 / 4);
