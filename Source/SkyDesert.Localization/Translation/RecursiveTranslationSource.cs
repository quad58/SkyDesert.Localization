using System;

namespace SkyDesert.Localization.Translation
{
    public sealed class RecursiveTranslationSource : ITranslationSource
    {
        public RecursiveTranslationSource(ITranslationSource innerTranslationSource, IPlaceholdersTranslator placeholdersTranslator)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));
            if (placeholdersTranslator == null) throw new ArgumentNullException(nameof(placeholdersTranslator));

            InnerTranslationSource = innerTranslationSource;
            PlaceholdersTranslator = placeholdersTranslator;
        }

        public RecursiveTranslationSource(ITranslationSource innerTranslationSource)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));

            InnerTranslationSource = innerTranslationSource;
            PlaceholdersTranslator = new PlaceholdersTranslator(InnerTranslationSource);
        }

        private ITranslationSource InnerTranslationSource { get; }
        private IPlaceholdersTranslator PlaceholdersTranslator { get; }

        public bool TryGetTranslation(string key, out string translation)
        {
            if (InnerTranslationSource.TryGetTranslation(key, out string innerTranslation))
            {
                translation = PlaceholdersTranslator.TranslatePlaceholders(innerTranslation);
                return true;
            }
            translation = innerTranslation;
            return false;
        }
    }
}
