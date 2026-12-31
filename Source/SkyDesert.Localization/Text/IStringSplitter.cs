using System.Collections.Generic;

namespace SkyDesert.Localization.Text
{
    public interface IStringSplitter
    {
        IEnumerable<string> Split(string input, char separator);
    }
}
