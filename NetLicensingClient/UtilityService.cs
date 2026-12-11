using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Utility Service.
    /// </summary>
    public partial class UtilityService
    {
        /// <summary>
        /// Returns all license types.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<String> listLicenseTypes(Context context)
        {

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.LICENSE_TYPES , null);

            List<String> licenseTypes = new List<String>();
            if (output.items.item != null) {
                foreach (item i in output.items.item) {
                    if (Constants.Utility.LICENSE_TYPE.Equals (i.type)) {
                        foreach (property p in i.property) {
                            if (p.name == Constants.NAME) {
                                licenseTypes.Add (p.Value);
                            }
                        }
                    }
                }
            }
            return licenseTypes;
        }

        /// <summary>
        /// Returns all licensing models.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<String> listLicensingModels(Context context)
        {

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.LICENSING_MODELS, null);

            List<String> licensingModels = new List<String>();
            if (output.items.item != null) {
                foreach (item i in output.items.item) {
                    if (Constants.Utility.LICENSING_MODELS_PROPERTIES.Equals (i.type)) {
                        foreach (property p in i.property) {
                            if (p.name == Constants.NAME) {
                                licensingModels.Add (p.Value);
                            }
                        }
                    }
                }
            }
            return licensingModels;
        }

    
        /// <summary>
        /// Returns all countries with their VAT rate and EU membership.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<Country> listCountries(Context context)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.COUNTRIES, null);
            return Utilities.toList(output, i => new Country(i));
        }

        /// <summary>
        /// Returns the codes of all supported currencies, for example <c>EUR</c>.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<String> listCurrencies(Context context)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.CURRENCIES, null);
            return namesOfType(output, Constants.Utility.CURRENCY_TYPE);
        }
    }
}
