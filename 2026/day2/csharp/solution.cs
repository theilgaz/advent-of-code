var program = File.ReadAllText("input.txt").Trim().Select(c => "roygbv".IndexOf(c)).ToList();
int Dist(int from, int to) => (to - from + 5) % 6 + 1;

int pos = 0, part1 = 0;
foreach (var next in program)
{
    part1 += Dist(pos, next);
    pos = next;
}

var left = new int[6];
foreach (var c in program) left[c]++;

pos = 0;
var part2 = 0;
foreach (var _ in program)
{
    // same color is 6 away, the one behind it 5, and so on
    var next = pos;
    while (left[next] == 0) next = (next + 5) % 6;
    left[next]--;
    part2 += Dist(pos, next);
    pos = next;
}

Console.WriteLine(part1);
Console.WriteLine(part2);
