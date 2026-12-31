using System;
using System.Collections.Generic;
using System.Text;

namespace SkyDesert.Localization.Text
{
    public sealed class Unescaper : IUnescaper
    {
        public Unescaper(HashSet<char> escapableCharacters)
        {
            EscapableCharacters = escapableCharacters;
        }

        public Unescaper(char[] escapableCharacters)
        {
            EscapableCharacters = new HashSet<char>(escapableCharacters);
        }

        private HashSet<char> EscapableCharacters { get; }

        public string Unescape(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            StringBuilder stringBuilder = new StringBuilder(input.Length);

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == '\\' && i < input.Length - 1 && EscapableCharacters.Contains(input[i + 1]))
                {
                    i++;
                }
                stringBuilder.Append(input[i]);
            }

            return stringBuilder.ToString();
        }
    }
}
