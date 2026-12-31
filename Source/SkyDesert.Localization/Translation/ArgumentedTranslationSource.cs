using SkyDesert.Localization.Text;
using System;
using System.Collections.Generic;

namespace SkyDesert.Localization.Translation
{
    public sealed class ArgumentedTranslationSource : ITranslationSource
    {
        public ArgumentedTranslationSource(ITranslationSource innerTranslationSource, ICharacterFinder characterFinder, IStringSplitter stringSplitter, IPlaceholdersReplacer placeholdersReplacer)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));
            if (characterFinder == null) throw new ArgumentNullException(nameof(characterFinder));
            if (stringSplitter == null) throw new ArgumentNullException(nameof(stringSplitter));
            if (placeholdersReplacer == null) throw new ArgumentNullException(nameof(placeholdersReplacer));

            InnerTranslationSource = innerTranslationSource;
            CharacterFinder = characterFinder;
            StringSplitter = stringSplitter;
            PlaceholdersReplacer = placeholdersReplacer;
        }

        public ArgumentedTranslationSource(ITranslationSource innerTranslationSource)
        {
            if (innerTranslationSource == null) throw new ArgumentNullException(nameof(innerTranslationSource));

            InnerTranslationSource = innerTranslationSource;
            CharacterFinder = new EscapedSkippingCharacterFinder();
            StringSplitter = new StringSplitter();
            PlaceholdersReplacer = new PlaceholdersReplacer();
        }

        private ITranslationSource InnerTranslationSource { get; }
        private ICharacterFinder CharacterFinder { get; }
        private IStringSplitter StringSplitter { get; }
        private IPlaceholdersReplacer PlaceholdersReplacer { get; }

        public bool TryGetTranslation(string key, out string translation)
        {
            int openBracketIndex = CharacterFinder.FindCharacter(key, '(');

            if (openBracketIndex == -1)
            {
                return InnerTranslationSource.TryGetTranslation(key, out translation);
            }

            int closeBracketIndex = CharacterFinder.FindCharacter(key, ')');
            if (closeBracketIndex != key.Length - 1)
            {
                if (closeBracketIndex != -1)
                {
                    throw new TranslationTextAfterBracketException(key);
                }
                throw new TranslationUnclosedBracketException(key);
            }

            string keyName = key.Substring(0, openBracketIndex).Trim();

            if (string.IsNullOrEmpty(keyName))
            {
                throw new TranslationArgumentsWithoutKeyNameException(key);
            }

            if (InnerTranslationSource.TryGetTranslation(keyName, out translation))
            {
                Dictionary<string, string> arguments = ParseArguments(key, key.Substring(openBracketIndex + 1, key.Length - openBracketIndex - 2));

                translation = PlaceholdersReplacer.ReplacePlaceholders(translation, (string placeholder, out string result) =>
                {
                    if (arguments.TryGetValue(placeholder, out result))
                    {
                        return true;
                    }
                    return false;
                });

                return true;
            }

            return false;
        }

        private Dictionary<string, string> ParseArguments(string key, string input)
        {
            Dictionary<string, string> argumentPairs = new Dictionary<string, string>();

            IEnumerable<string> arguments = StringSplitter.Split(input, ',');
            using (IEnumerator<string> enumerator = arguments.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    string argument = enumerator.Current;

                    int equalsIndex = CharacterFinder.FindCharacter(argument, '=');
                    if (equalsIndex == -1)
                    {
                        throw new TranslationArgumentWithoutValueException(key, argument);
                    }

                    string argumentName = argument.Substring(0, equalsIndex).Trim();
                    string argumentValue = argument.Substring(equalsIndex + 1, argument.Length - equalsIndex - 1);

                    if (argumentPairs.ContainsKey(argumentName))
                    {
                        throw new TranslationArgumentDuplicateException(key, argument);
                    }
                    argumentPairs.Add(argumentName, argumentValue);
                }
            }

            return argumentPairs;
        }
    }
}
