using System;
using System.Text;

namespace SkyDesert.Localization.Text
{
    public class PlaceholdersReplacer : IPlaceholdersReplacer
    {
        protected PlaceholdersReplacer(bool skipEscaped, char placeholderOpenCharacter, char placeholderCloseCharacter)
        {
            SameOpenClosePlaceholderCharactersException.ThrowIfSame(placeholderOpenCharacter, placeholderCloseCharacter);

            SkipEscaped = skipEscaped;
            PlaceholderOpenCharacter = placeholderOpenCharacter;
            PlaceholderCloseCharacter = placeholderCloseCharacter;
        }

        public PlaceholdersReplacer(bool skipEscaped = true) : this(skipEscaped, '{', '}')
        {

        }

        private bool SkipEscaped { get; }
        protected char PlaceholderOpenCharacter { get; }
        protected char PlaceholderCloseCharacter { get; }

        public string ReplacePlaceholders(string input, PlaceholderResolver resolver)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));

            StringBuilder stringBuilder = new StringBuilder(input.Length);

            int openBraceIndex = -1;
            int appendedIndex = 0;
            for (int i = 0; i < input.Length; i++)
            {
                char character = input[i];

                if (SkipEscaped && character == '\\')
                {
                    i++;
                    continue;
                }

                if (character == PlaceholderOpenCharacter)
                {
                    openBraceIndex = i;
                    stringBuilder.Append(input, appendedIndex, i - appendedIndex);
                    appendedIndex = i;
                }
                else if (character == PlaceholderCloseCharacter && openBraceIndex != -1)
                {
                    string placeholder = input.Substring(openBraceIndex + 1, i - appendedIndex - 1);
                    if (resolver(placeholder, out string result))
                    {
                        stringBuilder.Append(result);
                        appendedIndex = i + 1;
                    }
                    else
                    {
                        appendedIndex = openBraceIndex;
                    }
                    openBraceIndex = -1;
                }
            }

            stringBuilder.Append(input, appendedIndex, input.Length - appendedIndex);

            return stringBuilder.ToString();
        }
    }
}
