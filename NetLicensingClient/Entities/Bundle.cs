using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.RestController;

namespace NetLicensingClient.Entities
{
    /// <summary>
    /// A set of license templates that can be obtained together.
    /// See https://netlicensing.io/wiki/restful-api for details.
    /// </summary>
    public class Bundle : BaseEntity
    {
        /// <summary>Bundle name.</summary>
        public String name { get; set; }

        /// <summary>Bundle description.</summary>
        public String description { get; set; }

        /// <summary>Price of the bundle.</summary>
        public Decimal? price { get; set; }

        /// <summary>Currency of the price.</summary>
        public String currency { get; set; }

        /// <summary>
        /// Numbers of the license templates in the bundle. Not sent if null; an empty list is sent as an empty value.
        /// </summary>
        public List<String> licenseTemplateNumbers { get; set; }

        /// <summary>License template numbers reported by the server as stale. Read only.</summary>
        public List<String> staleLicenseTemplateNumbers { get; private set; }

        /// <summary>Number of the product the bundle belongs to. Read only.</summary>
        public String productNumber { get; private set; }

        /// <summary>Custom properties of the bundle.</summary>
        public Dictionary<String, String> bundleProperties { get; private set; }

        /// <summary>Creates an empty bundle.</summary>
        public Bundle()
        {
            bundleProperties = new Dictionary<String, String>();
        }

        // construct from REST response item
        internal Bundle(item source)
        {
            if (!Constants.Bundle.TYPE_NAME.Equals(source.type))
            {
                throw new NetLicensingException(String.Format("Wrong object type '{0}', expected '{1}'", source.type ?? "<null>", Constants.Bundle.TYPE_NAME));
            }
            bundleProperties = new Dictionary<String, String>();
            foreach (property p in source.property)
            {
                switch (p.name)
                {
                    case Constants.NAME:
                        name = p.Value;
                        break;
                    case Constants.Bundle.DESCRIPTION:
                        description = p.Value;
                        break;
                    case Constants.PRICE:
                        price = Utilities.CheckedParseDecimal(p.Value, Constants.PRICE);
                        break;
                    case Constants.CURRENCY:
                        currency = p.Value;
                        break;
                    case Constants.Bundle.LICENSE_TEMPLATE_NUMBERS:
                        licenseTemplateNumbers = Utilities.splitList(p.Value);
                        break;
                    case Constants.Bundle.STALE_LICENSE_TEMPLATE_NUMBERS:
                        staleLicenseTemplateNumbers = Utilities.splitList(p.Value);
                        break;
                    case Constants.Product.PRODUCT_NUMBER:
                        productNumber = p.Value;
                        break;
                    default:
                        if (!base.setFromProperty(p)) // Not BaseEntity property?
                        {
                            bundleProperties[p.name] = p.Value;
                        }
                        break;
                }
            }
        }

        /// <inheritdoc/>
        public override String ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Constants.Bundle.TYPE_NAME).Append("[").Append(base.ToString());
            foreach (KeyValuePair<String, String> prop in ToDictionary().Where(p => p.Key != Constants.NUMBER && p.Key != Constants.ACTIVE))
            {
                sb.Append(", ").Append(prop.Key).Append("=").Append(prop.Value);
            }
            sb.Append("]");
            return sb.ToString();
        }

        internal new Dictionary<String, String> ToDictionary()
        {
            Dictionary<String, String> dict = base.ToDictionary();
            if (name != null) dict[Constants.NAME] = name;
            if (description != null) dict[Constants.Bundle.DESCRIPTION] = description;
            if (price.HasValue) dict[Constants.PRICE] = Utilities.CheckedDecimalToString(price);
            if (currency != null) dict[Constants.CURRENCY] = currency;
            if (licenseTemplateNumbers != null) dict[Constants.Bundle.LICENSE_TEMPLATE_NUMBERS] = String.Join(",", licenseTemplateNumbers);
            foreach (KeyValuePair<String, String> prop in bundleProperties)
            {
                // set by NetLicensing, not sent back
                if (prop.Key == "productNumber" || prop.Key == "staleLicenseTemplateNumbers") continue;
                dict[prop.Key] = prop.Value;
            }
            return dict;
        }
    }
}
