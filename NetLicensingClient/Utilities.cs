using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.Entities;
using System.Globalization;

namespace NetLicensingClient.RestController
{
    static class Utilities
    {
        public static NumberFormatInfo NetLicensingNumberFormat { get; private set; }

        static Utilities()
        {
            NetLicensingNumberFormat = new NumberFormatInfo();
            NetLicensingNumberFormat.NumberDecimalSeparator = ".";
        }

        public static Dictionary<String, String> forceCascadeToDict(Boolean forceCascade)
        {
            Dictionary<String, String> dict = new Dictionary<String, String>();
            dict[Constants.CASCADE] = Convert.ToString(forceCascade).ToLower();
            return dict;
        }

        public static Dictionary<String, String> filterToDict(String filter)
        {
            Dictionary<String, String> dict = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                dict[Constants.FILTER] = filter;
            }
            return dict;
        }

        /// <summary>Splits a comma separated property value.</summary>
        public static List<String> splitList(String value)
        {
            return (value ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        public static Page<T> toList<T>(netlicensing source, Func<item, T> convert)
        {
            return new Page<T>(source.items.item == null ? Enumerable.Empty<T>() : source.items.item.Select(convert), source.items);
        }

        /// <summary>
        /// Escapes a value used as a segment of the request path. Throws <see cref="NetLicensingException"/> for an empty
        /// value, "." and "..", which would address another resource.
        /// </summary>
        public static String pathSegment(String value)
        {
            if (String.IsNullOrEmpty(value) || value == "." || value == "..")
            {
                throw new NetLicensingException(String.Format("Illegal entity number or path value: '{0}'", value));
            }
            return Uri.EscapeDataString(value);
        }

        public static Boolean CheckedParseBoolean(String source, String propertyName)
        {
            Boolean val;
            if (Boolean.TryParse(source, out val))
            {
                return val;
            }
            else
            {
                throw new NetLicensingException(String.Format("Expected value representing boolean for property '{0}', got '{1}'", propertyName, source));
            }
        }

        public static Decimal CheckedParseDecimal(String source, String propertyName)
        {
            Decimal val;
            if (Decimal.TryParse(source, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, NetLicensingNumberFormat, out val))
            {
                return val;
            }
            else
            {
                throw new NetLicensingException(String.Format("Expected value representing decimal for property '{0}', got '{1}'", propertyName, source));
            }
        }

        public static String CheckedDecimalToString(Decimal? source)
        {
            if (source.HasValue)
            {
                return source.Value.ToString("F2", NetLicensingNumberFormat);
            }
            else
            {
                return "";
            }
        }

    }
}
