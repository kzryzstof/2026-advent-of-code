namespace Octelys.AdventOfCode.FulminatingFarmland.IO;

public sealed class InstructionsReader
{
    public async Task<string> GetInstructionsAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        return await reader.ReadLineAsync() ?? "";
    }
}