namespace Octelys.AdventOfCode.PerilousPier.IO;

public static class InstructionsReader
{
    public static async IAsyncEnumerable<string> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        do
        {
            var line = await reader.ReadLineAsync();

            if (line is null)
            {
                yield break;
            }
            
            yield return line;

        } while(true);
    }
}