using System.Text;
using Octelys.AdventOfCode.FoggyForest.Entities;

namespace Octelys.AdventOfCode.FoggyForest.Services;

public class SquaresFinder
{
    public static long Count(Forest forest)
    {
        long totalSquares = 0;

        foreach (var tree in forest.Trees)
        {
            int size = 0;

            do
            {
                size++;
                
                var topRightCorner = tree.Position.TopRightCorner(size);
                var bottomRightCorner = tree.Position.BottomRightCorner(size);
                var bottomLeftCorner = tree.Position.BottomLeftCorner(size);

                if (!forest.IsIn(topRightCorner) || !forest.IsIn(bottomRightCorner) || !forest.IsIn(bottomLeftCorner))
                {
                    break;
                }

                if (!forest.IsTreeAt(topRightCorner))
                {
                    continue;
                }

                if (!forest.IsTreeAt(bottomRightCorner))
                {
                    continue;
                }

                if (!forest.IsTreeAt(bottomLeftCorner))
                {
                    continue;
                }

                totalSquares++;
                
            } while (true);
        }
        
        
        return totalSquares;
    }
}