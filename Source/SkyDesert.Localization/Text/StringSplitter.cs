using System;
using System.Collections.Generic;

namespace SkyDesert.Localization.Text
{
    public sealed class StringSplitter : IStringSplitter
    {
        public StringSplitter(ICharacterFinder characterFinder)
        {
            if (characterFinder == null) throw new ArgumentNullException(nameof(characterFinder));

            CharacterFinder = characterFinder;
        }

        public StringSplitter()
        {
            CharacterFinder = new EscapedSkippingCharacterFinder();
        }

        private ICharacterFinder CharacterFinder { get; }

        public IEnumerable<string> Split(string input, char separator)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            int i = 0;

            while (i < input.Length)
            {
                int separatorIndex = CharacterFinder.FindCharacter(input, separator, i);
                if (separatorIndex == -1)
                {
                    yield return input.Substring(i, input.Length - i);
                    break;
                }

                yield return input.Substring(i, separatorIndex - i);

                i = separatorIndex + 1;
            }
        }
    }
}
