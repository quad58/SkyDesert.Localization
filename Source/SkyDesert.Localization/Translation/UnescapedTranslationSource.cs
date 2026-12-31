using SkyDesert.Localization.Text;
using System;
using System.Collections.Generic;

namespace SkyDesert.Localization.Translation
{
    public sealed class UnescapedTranslationSource : ITranslationSource
    {
        public UnescapedTranslationSource(ITranslationSource innerTranslationSource, IUnescaper unescaper)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));
            if (unescaper == null) throw new ArgumentNullException(nameof(unescaper));

            InnerTranslationSource = innerTranslationSource;
            Unescaper = unescaper;
        }

        public UnescapedTranslationSource(ITranslationSource innerTranslationSource)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));

            InnerTranslationSource = innerTranslationSource;
            Unescaper = new Unescaper(new HashSet<char> { '(', ')', '=', ',', '{', '}', '\\' });
        }

        private ITranslationSource InnerTranslationSource { get; }
        private IUnescaper Unescaper { get; }

        public bool TryGetTranslation(string key, out string translation)
        {
            if (InnerTranslationSource.TryGetTranslation(key, out translation))
            {
                translation = Unescaper.Unescape(translation);

                return true;
            }
            return false;
        }
    }
}
