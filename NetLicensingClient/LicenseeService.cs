using System;
using System.Collections.Generic;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Licensee Service.
    /// </summary>
    public partial class LicenseeService
    {
        /// <summary>
        /// Creates new licensee object with given properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Licensee create(Context context, String productNumber, Licensee newLicensee)
        {
            newLicensee.productNumber = productNumber;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Licensee.ENDPOINT_PATH, newLicensee.ToDictionary());
            return new Licensee(output.items.item[0]);
        }

        /// <summary>
        /// Gets licensee by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Licensee get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Licensee.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Licensee(output.items.item[0]);
        }

        /// <summary>
        /// Returns all licensees of a vendor.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<Licensee> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter)) 
            {
                parameters.Add(Constants.FILTER, filter);
            } 

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Licensee.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new Licensee(i));
        }

        /// <summary>
        /// Updates licensee properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Licensee update(Context context, String number, Licensee updateLicensee)
        {
            updateLicensee.number = number;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Licensee.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateLicensee.ToDictionary());
            return new Licensee(output.items.item[0]);
        }

        /// <summary>
        /// Deletes licensee.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number, Boolean forceCascade)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.Licensee.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), Utilities.forceCascadeToDict(forceCascade));
        }

        /// <summary>
        /// Validates active licenses of the licensee.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        [System.Obsolete("validate(Context, String, String, String, ValidationParameters) is obsolete, use validate(Context, String, ValidationParameters) instead")]
        public static ValidationResult validate(Context context, String number, String productNumber, String licenseeName, ValidationParameters validationParameters)
        {
            if (!String.IsNullOrEmpty(productNumber)) 
            {
                validationParameters.setProductNumber(productNumber);
            }
            if (!String.IsNullOrEmpty(licenseeName)) 
            {
                validationParameters.setLicenseeName(licenseeName);
            }

            return validate(context, number, validationParameters);
        }

        /// <summary>
        /// Validates active licenses of the licensee.
        /// In the case of multiple product modules validation, required parameters indexes will be added automatically.
        /// See NetLicensingAPI for details: https://netlicensing.io/wiki/licensee-services#validate-licensee
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static ValidationResult validate(Context context, String number, ValidationParameters validationParameters, int timeoutInMilliseconds = 100000)
        {
            return ValidationService.validate(context, number, validationParameters, timeoutInMilliseconds);
        }

        /// <summary>
        /// Transfer licenses between licensees.
        /// https://netlicensing.io/wiki/licensee-services#transfer-licenses
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void transfer (Context context, String number, String sourceLicenseeNumber)
        {
        	Dictionary<String, String> parameters = new Dictionary<String, String> ();
        	if (!String.IsNullOrEmpty (sourceLicenseeNumber)) {
        		parameters.Add ("sourceLicenseeNumber", sourceLicenseeNumber);
        	}
        	NetLicensingAPI.request (context, NetLicensingAPI.Method.POST, Constants.Licensee.ENDPOINT_PATH + "/" + Utilities.pathSegment(number) + "/" + Constants.Licensee.ENDPOINT_PATH_TRANSFER, parameters);
        }

    }
}
