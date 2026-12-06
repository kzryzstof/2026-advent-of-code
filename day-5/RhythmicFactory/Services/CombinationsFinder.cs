using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class CombinationsFinder
{
    public void FindCombinations(IList<IAction> actions)
    {
        long screen = 0;
        
        Dictionary<int, IList<IAction>> combinations = new ();
        
        //  Let's starts with buttons that add a number to the screen
        var addButtons = actions.Where(a => a is AddAction);
        
        
    }
}