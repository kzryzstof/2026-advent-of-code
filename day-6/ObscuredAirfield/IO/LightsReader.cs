using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.IO;

public static class LightsReader
{
    public static async Task<IDictionary<string, Light>> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        Dictionary<string, Light> allLights = [];

        do
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
            {
                return allLights;
            }
            
            var lights = line.Split("-", StringSplitOptions.RemoveEmptyEntries);
            
            var lightId = lights[0];
            
            var lightsConnectedTo = lights[1]
                .Split(",", StringSplitOptions.RemoveEmptyEntries);

            if (!allLights.TryGetValue(lightId, out Light? light))
            {
                light = new Light(lightId);
                allLights.Add(lightId, light);
            }

            foreach (var lightIdConnectedTo in lightsConnectedTo)
            {
                if (!allLights.TryGetValue(lightIdConnectedTo, out Light? lightConnectedTo))
                {
                    lightConnectedTo = new Light(lightIdConnectedTo);
                    allLights.Add(lightIdConnectedTo, lightConnectedTo);
                }

                light.ConnectTo(lightConnectedTo);
            }

        } while (true);
    }
}