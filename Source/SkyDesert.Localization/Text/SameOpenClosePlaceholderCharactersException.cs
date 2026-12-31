using System;

namespace SkyDesert.Localization.Text
{
    public sealed class SameOpenClosePlaceholderCharactersException : ArgumentException
    {
        private SameOpenClosePlaceholderCharactersException(char character) : base($"Same open and close placeholder characters.")
        {
            Character = character;
        }

        public char Character { get; }

        public override string ToString()
        {
            return LocalizationException.Format(this, new LocalizationExceptionDetail[] { new LocalizationExceptionDetail(nameof(Character), Character.ToString()) });
        }

        public static void ThrowIfSame(char openCharacter, char closeCharacter)
        {
            if (openCharacter == closeCharacter) throw new SameOpenClosePlaceholderCharactersException(openCharacter);
        }
    }
}
