using Octelys.AdventOfCode.FoggyForest.Entities;

namespace Octelys.AdventOfCode.FoggyForest.IO;

public sealed class ForestReader
{
    public async Task<Forest> GetForestAsync(Stream fileStream)
    {
        List<Tree> trees = new();
        int width = 0;
        int height = 0;
        
        using var reader = new StreamReader(fileStream);

        do
        {
            var line = await reader.ReadLineAsync();

            if (line is null)
            {
                break;
            }

            
            if (width == 0)
            {
                width = line.Length;
            }
            
            for(int x = 0; x < line.Length; x++)
            {
                if (line[x] == '#')
                {
                    trees.Add(new Tree(new Coordinates(x, height - 1)));
                }
            }
            
            height++;

        } while(true);

        return new Forest(width, height, trees);
    }
}