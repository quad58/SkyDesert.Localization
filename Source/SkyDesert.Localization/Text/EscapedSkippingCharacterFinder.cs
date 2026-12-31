using System;

namespace SkyDesert.Localization.Text
{
    public sealed class EscapedSkippingCharacterFinder : ICharacterFinder
    {
        public int FindCharacter(string input, char character, int startIndex)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (startIndex < 0 || startIndex > input.Length) throw new ArgumentOutOfRangeException(nameof(startIndex));

            for (int i = startIndex; i < input.Length; i++)
            {
                if (input[i] == '\\')
                {
                    i++;
                    continue;
                }
                else if (input[i] == character)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
