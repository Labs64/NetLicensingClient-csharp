using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class BundleService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Bundle> createAsync(Context context, Bundle newBundle, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.Bundle.ENDPOINT_PATH, newBundle.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Bundle> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<Bundle>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.Bundle.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new Bundle(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<Bundle> updateAsync(Context context, String number, Bundle updateBundle, CancellationToken cancellationToken = default)
        {
            updateBundle.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateBundle.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Bundle(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>Asynchronous version of <c>obtain</c>.</summary>
        public static async Task<List<License>> obtainAsync(Context context, String number, String licenseeNumber, String transactionNumber = null, CancellationToken cancellationToken = default)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            parameters[Constants.Licensee.LICENSEE_NUMBER] = licenseeNumber;
            if (!String.IsNullOrEmpty(transactionNumber))
            {
                parameters[Constants.Transaction.TRANSACTION_NUMBER] = transactionNumber;
            }
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number) + "/" + Constants.Bundle.ENDPOINT_PATH_OBTAIN, parameters, cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new License(i));
        }

        private static String itemPath(String number)
        {
            return Constants.Bundle.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
