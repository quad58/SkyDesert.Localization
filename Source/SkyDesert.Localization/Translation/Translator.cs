using System;

namespace SkyDesert.Localization.Translation
{
    public sealed class Translator : ITranslationSource
    {
        public Translator(ITranslationSource baseTranslationSource, bool argumentsParsing = true, int maxRecursionDepth = 32)
        {
            if (baseTranslationSource == null) throw new ArgumentNullException(nameof(baseTranslationSource));
            if (maxRecursionDepth < 0) throw new ArgumentOutOfRangeException(nameof(maxRecursionDepth));

            ITranslationSource currentTranslationSource = baseTranslationSource;
            if (argumentsParsing)
            {
                currentTranslationSource = new ArgumentedTranslationSource(currentTranslationSource);
            }
            if (maxRecursionDepth > 0)
            {
                currentTranslationSource = new RecursiveTranslationSource(currentTranslationSource, new PlaceholdersTranslator(currentTranslationSource, maxRecursionDepth));
            }
            TranslationSource = new UnescapedTranslationSource(currentTranslationSource);
        }

        private ITranslationSource TranslationSource { get; }

        public bool TryGetTranslation(string key, out string translation)
        {
            return TranslationSource.TryGetTranslation(key, out translation);
        }
    }
}
