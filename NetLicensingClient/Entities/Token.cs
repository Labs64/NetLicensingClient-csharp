using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NetLicensingClient.Entities
{
    /// <summary>
    /// Represents Token. See NetLicensingAPI JavaDoc for details:
    /// https://go.netlicensing.io/javadoc/v2/com/labs64/netlicensing/domain/entity/Token.html
    /// </summary>
    public class Token : BaseEntity
    {
        private static readonly HashSet<String> readOnlyProperties = new HashSet<String>
        {
            Constants.Token.TOKEN_PROP_SHOP_URL,
            Constants.Token.TOKEN_PROP_VENDORNUMBER,
            "oAuth",
            Constants.Token.TOKEN_PROP_CUSTOMER_PORTAL_URL
        };
        /// <summary>
        /// Type of the token. See NetLicensingAPI JavaDoc for details:
        /// https://go.netlicensing.io/javadoc/v2/com/labs64/netlicensing/domain/entity/Token.html
        /// </summary>
        public String tokenType { get; set; }

        /// <summary>
        /// Custom properties of token. See NetLicensingAPI JavaDoc for details:
        /// https://go.netlicensing.io/javadoc/v2/com/labs64/netlicensing/domain/entity/Token.html
        /// </summary>
        public Dictionary<String, String> tokenProperties { get; private set; }

        // default constructor
        public Token()
        {
            tokenProperties = new Dictionary<String, String>();
        }

        // construct from REST response item
        internal Token(item source)
        {
            if (!Constants.Token.TYPE_NAME.Equals(source.type))
            {
                throw new NetLicensingException(String.Format("Wrong object type '{0}', expected '{1}'", (source.type != null) ? source.type : "<null>", Constants.Token.TYPE_NAME));
            }
            tokenProperties = new Dictionary<String, String>();
            foreach (property p in source.property)
            {
                if (!base.setFromProperty(p)) // Not BaseEntity property?
                {
                    // custom property; the type is also kept here for callers that read it from tokenProperties
                    if (Constants.Token.TOKEN_TYPE.Equals(p.name))
                    {
                        tokenType = p.Value;
                    }
                    if (!tokenProperties.ContainsKey(p.name))
                    {
                        tokenProperties.Add(p.name, p.Value);
                    }
                }
            }
        }

        public override String ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Constants.Token.TYPE_NAME);
            sb.Append("[");
            sb.Append(base.ToString());
            foreach (KeyValuePair<String, String> prop in tokenProperties)
            {
                sb.Append(", ");
                sb.Append(prop.Key);
                sb.Append("=");
                sb.Append(prop.Value);
            }
            sb.Append("]");
            return sb.ToString();
        }

        /// <summary>
        /// Expiration time.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public DateTimeOffset? expirationTime
        {
            get { return PropertyValues.Date(tokenProperties, "expirationTime"); }
            set { PropertyValues.Set(tokenProperties, "expirationTime", value); }
        }

        /// <summary>
        /// Target licensee of a SHOP or ACTION token.
        /// </summary>
        public String licenseeNumber
        {
            get { return PropertyValues.Text(tokenProperties, "licenseeNumber"); }
            set { PropertyValues.Set(tokenProperties, "licenseeNumber", value); }
        }

        /// <summary>
        /// Role of an APIKEY token.
        /// </summary>
        public String apiKeyRole
        {
            get { return PropertyValues.Text(tokenProperties, "apiKeyRole"); }
            set { PropertyValues.Set(tokenProperties, "apiKeyRole", value); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Vendor of the token.
        /// </summary>
        public String vendorNumber
        {
            get { return PropertyValues.Text(tokenProperties, "vendorNumber"); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Checkout link of a SHOP token.
        /// </summary>
        public String shopURL
        {
            get { return PropertyValues.Text(tokenProperties, "shopURL"); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Customer portal link of an ACTION token.
        /// </summary>
        public String customerPortalURL
        {
            get { return PropertyValues.Text(tokenProperties, "customerPortalURL"); }
        }

        internal new Dictionary<String, String> ToDictionary()
        {
            Dictionary<String, String> dict = base.ToDictionary();
            dict.Add(Constants.Token.TOKEN_TYPE, (tokenType == null) ? Constants.Token.TYPE_DEFAULT : tokenType);
            foreach (KeyValuePair<String, String> prop in tokenProperties)
            {
                // The shop URL, vendor, OAuth data and the customer portal URL are set by NetLicensing
                if (readOnlyProperties.Contains(prop.Key)) continue;
                dict[prop.Key] = prop.Value;
            }
            return dict;
        }

    }

}
