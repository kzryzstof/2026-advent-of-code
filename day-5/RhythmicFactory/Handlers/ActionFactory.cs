using System.Text.RegularExpressions;

namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public static class ActionFactory
{
    private static readonly Regex AddRegex = new (@"\[(?<Input>[0-9]*)\]");
    private static readonly Regex DivideRegex = new (@"\[\/(?<Input>[0-9]*)\]");
    private static readonly Regex MultiplyRegex = new (@"\[\*(?<Input>[0-9]*)\]");
    private static readonly Regex ReplaceRegex = new (@"\[(?<From>[0-9]*)->(?<To>[0-9]*)\]");
    private static readonly Regex BackspaceRegex = new (@"\[bksp\]");
    private static readonly Regex OctalRegex = new (@"\[oct\]");

    public static IAction Create(string action)
    {
        if (AddRegex.IsMatch(action))
        {
            Match match = AddRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new AddAction(input);
        }

        if (DivideRegex.IsMatch(action))
        {
            Match match = DivideRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new DivideAction(input);
        }

        if (MultiplyRegex.IsMatch(action))
        {
            var match = MultiplyRegex.Match(action);
            var input = long.Parse(match.Groups["Input"].Value);
            return new MultiplyAction(input);
        }

        if (ReplaceRegex.IsMatch(action))
        {
            var match = ReplaceRegex.Match(action);
            var from = long.Parse(match.Groups["From"].Value);
            var to = long.Parse(match.Groups["To"].Value);
            return new ReplaceAction(from, to);
        }

        if (BackspaceRegex.IsMatch(action))
        {
            return new BackspaceAction();
        }

        if (OctalRegex.IsMatch(action))
        {
            return new OctalAction();
        }
        
        throw new NotSupportedException();
    }
}