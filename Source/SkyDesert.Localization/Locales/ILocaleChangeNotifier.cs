using System;

namespace SkyDesert.Localization.Locales
{
    public interface ILocaleChangeNotifier
    {
        event Action<ILocale> OnLocaleChange;
    }
}
