using System;
using System.Collections.Generic;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the License Service.
    /// </summary>
    public partial class LicenseService
    {
        /// <summary>
        /// Creates new license object with given properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static License create(Context context, String licenseeNumber, String licenseTemplateNumber, String transactionNumber, License newLicense)
        {
            newLicense.licenseeNumber = licenseeNumber;
            newLicense.licenseTemplateNumber = licenseTemplateNumber;
            string transactionOldValue;
            if (newLicense.licenseProperties.TryGetValue(Constants.Transaction.TRANSACTION_NUMBER, out transactionOldValue))
            {
                newLicense.licenseProperties.Remove(Constants.Transaction.TRANSACTION_NUMBER);
            }
            newLicense.licenseProperties.Add(Constants.Transaction.TRANSACTION_NUMBER, transactionNumber);
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.License.ENDPOINT_PATH, newLicense.ToDictionary());
            return new License(output.items.item[0]);
        }

        /// <summary>
        /// Gets license by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static License get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.License.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new License(output.items.item[0]);
        }

        /// <summary>
        /// Returns all licenses of a vendor.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<License> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                parameters.Add(Constants.FILTER, filter);
            } 

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.License.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new License(i));
        }

        /// <summary>
        /// Updates license properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static License update(Context context, String number, String transactionNumber, License updateLicense)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.License.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateParameters(transactionNumber, updateLicense));
            return new License(output.items.item[0]);
        }

        /// <summary>
        /// Deletes license.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.License.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
        }

        /// <summary>
        /// Deletes license. With <paramref name="forceCascade"/> set, entities that depend on the license are deleted too.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number, Boolean forceCascade)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.License.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), Utilities.forceCascadeToDict(forceCascade));
        }

        private static Dictionary<String, String> updateParameters(String transactionNumber, License updateLicense)
        {
            Dictionary<String, String> parameters = updateLicense.ToDictionary();
            if (!String.IsNullOrEmpty(transactionNumber))
            {
                parameters[Constants.Transaction.TRANSACTION_NUMBER] = transactionNumber;
            }
            return parameters;
        }

    }
}
