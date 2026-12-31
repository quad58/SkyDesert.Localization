namespace SkyDesert.Localization.Locales
{
    public interface ILocale : ITranslationSource
    {
        string Identifier { get; }
    }
}
