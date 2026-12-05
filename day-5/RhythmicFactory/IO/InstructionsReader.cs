namespace Octelys.AdventOfCode.PerilousPier.IO;

public static class InstructionsReader
{
    public static async IAsyncEnumerable<string> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        var line = await reader.ReadToEndAsync();

        yield return line.Replace("\n", "");
    }
}