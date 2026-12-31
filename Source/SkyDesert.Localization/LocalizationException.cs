using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SkyDesert.Localization
{
    public abstract class LocalizationException : Exception
    {
        public LocalizationException() : base()
        {

        }

        public LocalizationException(string message) : base(message)
        {

        }

        public LocalizationException(string message, Exception innerException) : base(message, innerException)
        {

        }

        protected virtual IEnumerable<LocalizationExceptionDetail> Details => Enumerable.Empty<LocalizationExceptionDetail>();

        public override string ToString()
        {
            return Format(this, Details);
        }

        public static string Format(Exception exception, IEnumerable<LocalizationExceptionDetail> details)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append(exception.GetType().FullName);
            if (!string.IsNullOrEmpty(exception.Message))
            {
                stringBuilder.Append($": {exception.Message}");
            }

            using (IEnumerator<LocalizationExceptionDetail> enumerator = details.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    stringBuilder.Append(" (");
                    stringBuilder.Append(enumerator.Current.ToString());

                    while (enumerator.MoveNext())
                    {
                        stringBuilder.Append(", ");
                        stringBuilder.Append(enumerator.Current.ToString());
                    }
                    stringBuilder.Append(")");
                }
            }

            if (exception.InnerException != null)
            {
                stringBuilder.Append(" ---> ");
                stringBuilder.Append(exception.InnerException.ToString());
                stringBuilder.Append(Environment.NewLine);
                stringBuilder.Append("   --- End of inner exception stack trace ---");
            }

            stringBuilder.Append(Environment.NewLine);
            stringBuilder.Append(exception.StackTrace);

            return stringBuilder.ToString();
        }
    }
}
