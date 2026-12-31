using System;

namespace SkyDesert.Localization
{
    public static class TranslationSourceExtensions
    {
        public static string GetTranslation(this ITranslationSource translationSource, string key)
        {
            if (!translationSource.TryGetTranslation(key, out string translation))
            {
                throw new TranslationNotFoundException(key);
            }

            return translation;
        }

        public static string GetTranslation(this ITranslationSource translationSource, string key, string fallback)
        {
            if (fallback == null) throw new ArgumentNullException(nameof(fallback));

            if (translationSource.TryGetTranslation(key, out string translation))
            {
                return translation;
            }

            return fallback;
        }

        public static bool ContainsTranslation(this ITranslationSource translationSource, string key)
        {
            return translationSource.TryGetTranslation(key, out _);
        }
    }
}
