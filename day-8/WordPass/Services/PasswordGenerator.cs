using System.Text;
using Octelys.AdventOfCode.WordPass.Entities;

namespace Octelys.AdventOfCode.WordPass.Services;

public static class PasswordGenerator
{
    public static string Generate(Parameters parameters)
    {
        StringBuilder password = new StringBuilder(parameters.Seed, (int)(parameters.PasswordStart + parameters.PasswordLength));

        var startIndex = 0;
        var length = 1;
        
        while (password.Length <= parameters.PasswordStart + parameters.PasswordLength)
        {
            var extract = password.ToString(startIndex, length).ToCharArray();
            Array.Reverse(extract);
            password = password.Append(extract);
            
            startIndex++;
            length++;
        }
        
        return password.ToString((int)parameters.PasswordStart - 1, (int)parameters.PasswordLength);
    }
}