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
/*
Step 4:
abcdeacbedc
   ^^^^    vvvv
abcdeacbedccaed

Step 10:
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde
         ^^^^^^^^^^                               vvvvvvvvvv
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd

Step 11:
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd
          ^^^^^^^^^^^                                       vvvvvvvvvvv
abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
*/
            long originalIndex = parameters.PasswordStart + characterIndex;

            //  Based on the character index, we need to find in which step it was added.
            long step = FindStepForCharacterIndex(originalIndex);
            
            //  Now I need the index of the character in the seed that was added at this step.
            long firstIndexAtStep = step;
            
            long firstIndexStep = FindStepForCharacterIndex(firstIndexAtStep);
            
            long seedLengthAtStep = FindSeedLengthAtStep(parameters,firstIndexStep);
            
            password.Append(parameters.Seed[(int)originalIndex - 1]);
        }

        return password.ToString();
    }
    
    private static long FindStepForCharacterIndex(long characterIndex)
    {
        //  The size of the seed (Tn) based on the Step.
        //  Tₙ = n × (n + 1) / 2
        var r = (-1 + Math.Sqrt(1d + 8d * (double)characterIndex)) / 2d;
        return (long)Math.Round(r, 0, MidpointRounding.AwayFromZero);
    }
    
    private static long FindSeedLengthAtStep(Parameters parameters, long step)
    {
        //  The size of the seed (Tn) based on the Step.
        //  Tₙ = n × (n + 1) / 2
        return parameters.Seed.Length + step * (step + 1) / 2;
    }
}