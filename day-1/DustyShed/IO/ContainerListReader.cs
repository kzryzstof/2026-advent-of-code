namespace Octelys.AdventOfCode.DustyShed.IO;

public sealed class ContainerListReader
{
    public async Task<IReadOnlyList<long>> GetContainersAsync(Stream fileStream)
    {
        List<long> containers = [];
        
        using var reader = new StreamReader(fileStream);

        do
        {
            var line = await reader.ReadLineAsync();

            if (line is null)
            {
                return containers;
            }

            if (long.TryParse(line, out var id))
            {
                containers.Add(id);
            }
            
        } while (true);
    }
}