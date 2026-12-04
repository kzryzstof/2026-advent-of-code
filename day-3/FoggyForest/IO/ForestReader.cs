using Octelys.AdventOfCode.FoggyForest.Entities;

namespace Octelys.AdventOfCode.FoggyForest.IO;

public sealed class ForestReader
{
    public async Task<Forest> GetForestAsync(Stream fileStream)
    {
        List<Tree> trees = [];
        
        var width = 0;
        var height = 0;
        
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
            
            for(var x = 0; x < line.Length; x++)
            {
                if (line[x] == '#')
                {
                    trees.Add(new Tree(new Coordinates(x, height)));
                }
            }
            
            height++;

        } while(true);

        return new Forest(width, height, trees);
    }
}