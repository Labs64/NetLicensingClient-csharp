using System;
using System.Text;
using NetLicensingClient.RestController;

namespace NetLicensingClient.Entities
{
    /// <summary>A country as returned by <see cref="UtilityService.listCountries"/>.</summary>
    public class Country
    {
        /// <summary>ISO 3166-1 alpha-2 code, for example <c>DE</c>.</summary>
        public String code { get; private set; }

        /// <summary>English name of the country.</summary>
        public String name { get; private set; }

        /// <summary>VAT rate in percent, or null if NetLicensing has none for the country.</summary>
        public Decimal? vatPercent { get; private set; }

        /// <summary>True for member states of the European Union.</summary>
        public Boolean? isEu { get; private set; }

        internal Country(item source)
        {
            if (!Constants.Utility.COUNTRY_TYPE.Equals(source.type))
            {
                throw new NetLicensingException(String.Format("Wrong object type '{0}', expected '{1}'", source.type ?? "<null>", Constants.Utility.COUNTRY_TYPE));
            }
            foreach (property p in source.property ?? new property[0])
            {
                switch (p.name)
                {
                    case Constants.Utility.CODE: code = p.Value; break;
                    case Constants.NAME: name = p.Value; break;
                    case Constants.Utility.VAT_PERCENT: vatPercent = Utilities.CheckedParseDecimal(p.Value, Constants.Utility.VAT_PERCENT); break;
                    case Constants.Utility.IS_EU: isEu = Utilities.CheckedParseBoolean(p.Value, Constants.Utility.IS_EU); break;
                }
            }
        }

        /// <inheritdoc/>
        public override String ToString()
        {
            return new StringBuilder("Country[code=").Append(code)
                .Append(", name=").Append(name)
                .Append(", vatPercent=").Append(Utilities.CheckedDecimalToString(vatPercent))
                .Append(", isEu=").Append(isEu)
                .Append("]").ToString();
        }
    }
}
