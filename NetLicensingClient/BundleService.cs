using System;
using System.Collections.Generic;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Bundle Service. See https://netlicensing.io/wiki/restful-api for details.
    /// </summary>
    public partial class BundleService
    {
        /// <summary>Creates a new bundle.</summary>
        public static Bundle create(Context context, Bundle newBundle)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Bundle.ENDPOINT_PATH, newBundle.ToDictionary());
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Gets a bundle by its number.</summary>
        public static Bundle get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Bundle.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Returns all bundles of a vendor.</summary>
        public static List<Bundle> list(Context context, String filter)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Bundle.ENDPOINT_PATH, Utilities.filterToDict(filter));
            return Utilities.toList(output, i => new Bundle(i));
        }

        /// <summary>Updates bundle properties.</summary>
        public static Bundle update(Context context, String number, Bundle updateBundle)
        {
            updateBundle.number = number;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Bundle.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateBundle.ToDictionary());
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Deletes a bundle.</summary>
        public static void delete(Context context, String number)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.Bundle.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
        }

        /// <summary>Creates licenses for the licensee from all license templates of the bundle and returns them.</summary>
        public static List<License> obtain(Context context, String number, String licenseeNumber, String transactionNumber = null)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters[Constants.Licensee.LICENSEE_NUMBER] = licenseeNumber;
            if (!String.IsNullOrEmpty(transactionNumber))
            {
                parameters[Constants.Transaction.TRANSACTION_NUMBER] = transactionNumber;
            }
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Bundle.ENDPOINT_PATH + "/" + Utilities.pathSegment(number) + "/" + Constants.Bundle.ENDPOINT_PATH_OBTAIN, parameters);
            return Utilities.toList(output, i => new License(i));
        }
    }
}
