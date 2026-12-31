namespace SkyDesert.Localization.Text
{
    public static class CharacterFinderExtensions
    {
        public static int FindCharacter(this ICharacterFinder characterFinder, string input, char character)
        {
            return characterFinder.FindCharacter(input, character, 0);
        }
    }
}
