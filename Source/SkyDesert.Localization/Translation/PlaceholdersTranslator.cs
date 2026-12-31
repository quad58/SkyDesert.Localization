using SkyDesert.Localization.Text;
using System;

namespace SkyDesert.Localization.Translation
{
    public sealed class PlaceholdersTranslator : IPlaceholdersTranslator
    {
        public PlaceholdersTranslator(ITranslationSource innerTranslationSource, IPlaceholdersReplacer placeholdersReplacer, int maxRecursionDepth = 32)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));
            if (placeholdersReplacer == null) throw new ArgumentNullException(nameof(placeholdersReplacer));
            if (maxRecursionDepth < 0) throw new ArgumentOutOfRangeException(nameof(maxRecursionDepth));

            InnerTranslationSource = innerTranslationSource;
            PlaceholdersReplacer = placeholdersReplacer;
            MaxRecursionDepth = maxRecursionDepth;
        }

        public PlaceholdersTranslator(ITranslationSource innerTranslationSource, int maxRecursionDepth = 32)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));
            if (maxRecursionDepth < 0) throw new ArgumentOutOfRangeException(nameof(maxRecursionDepth));

            InnerTranslationSource = innerTranslationSource;
            PlaceholdersReplacer = new PlaceholdersReplacer();
            MaxRecursionDepth = maxRecursionDepth;
        }

        private ITranslationSource InnerTranslationSource { get; }
        private IPlaceholdersReplacer PlaceholdersReplacer { get; }
        private int MaxRecursionDepth { get; }

        private string TranslatePlaceholders(string input, int currentRecursionDepth)
        {
            if (currentRecursionDepth <= 0)
                return input;

            return PlaceholdersReplacer.ReplacePlaceholders(input, (string placeholder, out string result) =>
            {
                if (InnerTranslationSource.TryGetTranslation(placeholder, out string translation))
                {
                    result = TranslatePlaceholders(translation, currentRecursionDepth - 1);
                    return true;
                }
                result = null;
                return false;
            });
        }

        public string TranslatePlaceholders(string input)
        {
            return TranslatePlaceholders(input, MaxRecursionDepth);
        }
    }
}
