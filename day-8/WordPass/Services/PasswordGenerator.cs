using System.Text;
using Octelys.AdventOfCode.WordPass.Entities;

namespace Octelys.AdventOfCode.WordPass.Services;

public static class PasswordGenerator
{
    public static string Generate(Parameters parameters)
    {
        StringBuilder password = new StringBuilder(
            parameters.Seed,
            (int)(parameters.PasswordStart + parameters.PasswordLength));

        var startIndex = 0;
        var length = 1;
        
        while (password.Length <= parameters.PasswordStart + parameters.PasswordLength)
        {
            var extract = password
                .ToString(startIndex, length)
                .ToCharArray();
            
            Array.Reverse(extract);

            try
            {
                password = password.Append(extract);

                Console.Write(
                    $"[{startIndex:N0}] New seed Length: {length:N0} | Password Length {password.Length:N0}  \r");

                startIndex++;
                length++;
            }
            catch (ArgumentOutOfRangeException)
            {
                break;
            }
        }
        
        return password.ToString((int)parameters.PasswordStart - 1, (int)parameters.PasswordLength);
    }
    
    public static string Generate2(Parameters parameters)
    {
        StringBuilder password = new StringBuilder(
           string.Empty,
           (int)parameters.PasswordLength);

        for (long characterIndex = 0; characterIndex < parameters.PasswordLength; characterIndex++)
        {
            long stepOrIndex = parameters.PasswordStart + characterIndex;

            do
            {
                //  Based on the character index, we need to find in which step it was added.
                stepOrIndex = FindStepForCharacterIndex(stepOrIndex);

            } while (stepOrIndex > parameters.Seed.Length);
            
            password.Append(parameters.Seed[(int)stepOrIndex - 1]);
        }

        return password.ToString();
    }
    
    private static long FindStepForCharacterIndex(long characterIndex)
    {
        //  The size of the seed (Tn) based on the Step.
        //  Tₙ = n × (n + 1) / 2
        return (-1 + (long)Math.Ceiling(Math.Sqrt(1 + 8 * characterIndex))) / 2;
    }
}