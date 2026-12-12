using System;
using System.Collections.Generic;
using System.Globalization;
using NetLicensingClient.RestController;

namespace NetLicensingClient.Entities
{
    /// <summary>Typed access to the properties an entity keeps as text.</summary>
    internal static class PropertyValues
    {
        internal static String Text(IDictionary<String, String> properties, String name)
        {
            String value;
            return properties.TryGetValue(name, out value) ? value : null;
        }

        internal static Decimal? Decimal(IDictionary<String, String> properties, String name)
        {
            String value = Text(properties, name);
            return String.IsNullOrEmpty(value) ? (Decimal?)null : Utilities.CheckedParseDecimal(value, name);
        }

        internal static Boolean? Boolean(IDictionary<String, String> properties, String name)
        {
            String value = Text(properties, name);
            return String.IsNullOrEmpty(value) ? (Boolean?)null : Utilities.CheckedParseBoolean(value, name);
        }

        internal static DateTimeOffset? Date(IDictionary<String, String> properties, String name)
        {
            String value = Text(properties, name);
            if (String.IsNullOrEmpty(value)) return null;
            DateTimeOffset date;
            if (!DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out date))
            {
                throw new NetLicensingException(String.Format("Expected a date for '{0}', got '{1}'", name, value));
            }
            return date;
        }

        // null removes the property
        internal static void Set(IDictionary<String, String> properties, String name, String value)
        {
            if (value == null) properties.Remove(name);
            else properties[name] = value;
        }

        internal static void Set(IDictionary<String, String> properties, String name, Decimal? value)
        {
            Set(properties, name, value.HasValue ? Utilities.CheckedDecimalToString(value) : null);
        }

        internal static void Set(IDictionary<String, String> properties, String name, Boolean? value)
        {
            Set(properties, name, value.HasValue ? (value.Value ? "true" : "false") : null);
        }

        internal static void Set(IDictionary<String, String> properties, String name, DateTimeOffset? value)
        {
            Set(properties, name, value.HasValue
                ? value.Value.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture)
                : null);
        }
    }
}
