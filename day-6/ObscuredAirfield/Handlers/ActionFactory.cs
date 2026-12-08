using System.Text.RegularExpressions;

namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public static class ActionFactory
{
    private static readonly Regex AddRegex = new(@"\[(?<Input>[0-9]*)\]");
    private static readonly Regex DivideRegex = new(@"\[\/(?<Input>[0-9]*)\]");
    private static readonly Regex MultiplyRegex = new(@"\[\*(?<Input>[0-9]*)\]");
    private static readonly Regex ReplaceRegex = new(@"\[(?<From>[0-9]*)->(?<To>[0-9]*)\]");
    private static readonly Regex BackspaceRegex = new(@"\[bksp\]");
    private static readonly Regex OctalRegex = new(@"\[oct\]");

    public static IButton Create(string action)
    {
        if (AddRegex.IsMatch(action))
        {
            Match match = AddRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new AppendButton(input);
        }

        if (DivideRegex.IsMatch(action))
        {
            Match match = DivideRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new DivideButton(input);
        }

        if (MultiplyRegex.IsMatch(action))
        {
            Match match = MultiplyRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new MultiplyButton(input);
        }

        if (ReplaceRegex.IsMatch(action))
        {
            Match match = ReplaceRegex.Match(action);
            var from = long.Parse(match.Groups["From"].Value);
            var to = long.Parse(match.Groups["To"].Value);
            return new ReplaceButton(from, to);
        }

        if (BackspaceRegex.IsMatch(action)) return new BackspaceButton();

        if (OctalRegex.IsMatch(action)) return new OctalButton();

        throw new NotSupportedException();
    }
}