using Octelys.AdventOfCode.FoggyForest.Entities;

namespace Octelys.AdventOfCode.FoggyForest.Services;

public static class SquaresFinder
{
    public static long Count(Forest forest)
    {
        long totalSquares = 0;
        
        var tressCount = forest.Trees.Count;
        Console.WriteLine($"There are {tressCount} trees in the forest.");

        var treeId = 0;

        Parallel.ForEach(forest.Trees, topLeftTree =>
        {
            Interlocked.Increment(ref treeId);

            Console.Write($"Processing tree #{treeId:N0} of {tressCount:N0}        \r");

            Coordinates topLeftPosition = topLeftTree.Position;

            Parallel.For(topLeftPosition.X + 1, forest.Width, x =>
            {
                Parallel.For(topLeftPosition.Y, forest.Height, y =>
                {
                    var topRightPosition = new Coordinates(x, y);

                    if (!forest.IsIn(topRightPosition))
                    {
                        return;
                    }

                    if (!forest.IsTreeAt(topRightPosition))
                    {
                        return;
                    }

                    //  Computes the vector between the top left and top right corners of the square.
                    Vector vector = topRightPosition - topLeftPosition;

                    //  Determines the location of the bottom right corner of the square by rotating the vector 90
                    //  degrees and applying it to the top right corner.
                    Vector bottomRightVector = vector.Rotate90Degrees();
                    Coordinates bottomRightPosition = new Coordinates(topRightPosition.X, topRightPosition.Y)
                        .ToBottomRightCorner(bottomRightVector);

                    if (!forest.IsIn(bottomRightPosition) || !forest.IsTreeAt(bottomRightPosition))
                    {
                        return;
                    }

                    //  Determines the location of the bottom left corner of the square by rotating the vector 90 degrees
                    //  and applying it to the bottom right corner.
                    Vector bottomLeftVector = bottomRightVector.Rotate90Degrees();
                    Coordinates bottomLeftPosition = new Coordinates(bottomRightPosition.X, bottomRightPosition.Y)
                        .ToBottomLeftCorner(bottomLeftVector);

                    if (!forest.IsIn(bottomLeftPosition) || !forest.IsTreeAt(bottomLeftPosition))
                    {
                        return;
                    }

                    Interlocked.Increment(ref totalSquares);
                });
            });
        });
        
        return totalSquares;
    }
}