using System.Text;

string[] lines = File.ReadAllLines(args.Length > 0 ? args[0] : "input.txt");

string seed = ReadValue(lines[0]);
int start = int.Parse(ReadValue(lines[1]));
int length = int.Parse(ReadValue(lines[2]));

StringBuilder text = new StringBuilder(seed);
int step = 1;

while (text.Length < start - 1 + length)
{
    for (int i = 2 * step - 2; i >= step - 1; i--)
    {
        text.Append(text[i]);
    }

    step++;
}

Console.WriteLine(text.ToString(start - 1, length));

static string ReadValue(string line)
{
    return line.Split(": ")[1].Trim();
}
