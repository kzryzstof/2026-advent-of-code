using System.Text;
using Octelys.AdventOfCode.FoggyForest.Entities;

namespace Octelys.AdventOfCode.FoggyForest.Services;

public class SquaresFinder
{
    public static long Count(Forest forest)
    {
        long totalSquares = 0;
        bool toggle = false;
        
        foreach (var tree in forest.Trees)
        {
            Direction direction = Direction.New(1);

            do
            {
                direction.Next();
                
                var topRightCorner = tree.Position.TopRightCorner(direction);
                var bottomRightCorner = tree.Position.BottomRightCorner(direction);
                var bottomLeftCorner = tree.Position.BottomLeftCorner(direction);

                if (!forest.IsIn(topRightCorner))
                {
                    break;
                }

                if (!forest.IsIn(bottomRightCorner) || !forest.IsIn(bottomLeftCorner))
                {
                    direction = Direction.New(direction.OffsetX + 1);
                    continue;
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