namespace SkyDesert.Localization.Text
{
    public interface IPlaceholdersReplacer
    {
        string ReplacePlaceholders(string input, PlaceholderResolver resolve);
    }
}
