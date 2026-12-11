using System;
using System.Collections.Generic;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the LicenseTemplate Service.
    /// </summary>
    public partial class LicenseTemplateService
    {
        /// <summary>
        /// Creates new license template object with given properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static LicenseTemplate create(Context context, String productModuleNumber, LicenseTemplate newLicenseTemplate)
        {
            newLicenseTemplate.productModuleNumber = productModuleNumber;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.LicenseTemplate.ENDPOINT_PATH, newLicenseTemplate.ToDictionary());
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>
        /// Gets license template by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static LicenseTemplate get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.LicenseTemplate.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>
        /// Returns all license templates of a vendor.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<LicenseTemplate> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                parameters.Add(Constants.FILTER, filter);
            }

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.LicenseTemplate.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new LicenseTemplate(i));
        }
        /// <summary>
        /// Updates license template properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static LicenseTemplate update(Context context, String number, LicenseTemplate updateLicenseTemplate)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.LicenseTemplate.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateLicenseTemplate.ToDictionary());
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>
        /// Deletes license template.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number, Boolean forceCascade)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.LicenseTemplate.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), Utilities.forceCascadeToDict(forceCascade));
        }

    }
}