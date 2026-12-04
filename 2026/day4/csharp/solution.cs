// read the barcodes and skip the empty lines
var barcodes = File.ReadAllLines(args.Length > 0 ? args[0] : "input.txt")
    .Where(line => line.Length > 0)
    .ToArray();

// the printer repeats the instructions, so position i gets instruction i % p.
// a length p works if all known colors that land on the same instruction agree.
bool Works(string code, int p)
{
    for (int k = 0; k < p; k++)
    {
        char color = '?';
        for (int i = k; i < code.Length; i += p)
        {
            if (code[i] == '?') continue;
            if (color == '?') color = code[i];
            else if (color != code[i]) return false;
        }
    }
    return true;
}

// try every length from 1 up, p = length of the barcode always works
int Shortest(string code)
{
    for (int p = 1; p < code.Length; p++)
    {
        if (Works(code, p)) return p;
    }
    return Math.Max(code.Length, 1);
}

int total = 0;
foreach (var code in barcodes)
    total += Shortest(code);

Console.WriteLine(total);

// part 2
// it was one big barcode all along, so glue the lines together
string giant = string.Concat(barcodes);
Console.WriteLine(Shortest(giant));
