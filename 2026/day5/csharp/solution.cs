using System.Text.RegularExpressions;

var text = File.ReadAllText(args.Length > 0 ? args[0] : "input.txt");
var buttons = Regex.Matches(text, @"\[([^\]]+)\]").Select(m => Button.Parse(m.Groups[1].Value)).ToArray();
Console.WriteLine(new Microwave(buttons).Reachable(maxPresses: 3).Sum());

// part 2
Console.WriteLine(new Microwave(buttons, maxValue: 9999).Reachable().Sum());

abstract record Button
{
    public abstract long Press(long screen);

    public static Button Parse(string label) => label switch
    {
        "oct" => new Octal(),
        "bksp" => new Backspace(),
        ['*', .. var a] => new Multiply(long.Parse(a)),
        ['/', .. var a] => new Divide(long.Parse(a)),
        _ when label.Contains("->") => new Replace(label.Split("->")[0], label.Split("->")[1]),
        _ => new Append(label),
    };
}

record Append(string Digits) : Button { public override long Press(long s) => long.Parse(s == 0 ? Digits : s + Digits); }
record Multiply(long Factor) : Button { public override long Press(long s) => s * Factor; }
record Divide(long Divisor) : Button { public override long Press(long s) => s / Divisor; }
record Replace(string From, string To) : Button { public override long Press(long s) => long.Parse(s.ToString().Replace(From, To)); }
record Octal : Button { public override long Press(long s) => long.Parse(Convert.ToString(s, 8)); }
record Backspace : Button { public override long Press(long s) => s / 10; }

class Microwave(IEnumerable<Button> buttons, long maxValue = long.MaxValue)
{

    long Press(Button button, long screen)
    {
        long next = button.Press(screen);
        return next > maxValue ? screen : next;
    }

    public HashSet<long> Reachable(int maxPresses = int.MaxValue)
    {
        HashSet<long> seen = [0], current = [0];
        for (int i = 0; i < maxPresses && current.Count > 0; i++)
        {
            current = current.SelectMany(v => buttons.Select(b => Press(b, v)))
                             .Where(seen.Add)
                             .ToHashSet();
        }
        return seen;
    }
}
