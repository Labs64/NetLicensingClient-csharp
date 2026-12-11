using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class LicenseService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<License> createAsync(Context context, String licenseeNumber, String licenseTemplateNumber, String transactionNumber, License newLicense, CancellationToken cancellationToken = default)
        {
            newLicense.licenseeNumber = licenseeNumber;
            newLicense.licenseTemplateNumber = licenseTemplateNumber;
            newLicense.licenseProperties[Constants.Transaction.TRANSACTION_NUMBER] = transactionNumber;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.License.ENDPOINT_PATH, newLicense.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new License(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<License> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new License(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<License>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.License.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new License(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<License> updateAsync(Context context, String number, String transactionNumber, License updateLicense, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateParameters(transactionNumber, updateLicense), cancellationToken)
                .ConfigureAwait(false);
            return new License(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>Asynchronous version of <c>delete</c> with <paramref name="forceCascade"/>.</summary>
        public static async Task deleteAsync(Context context, String number, Boolean forceCascade, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), Utilities.forceCascadeToDict(forceCascade), cancellationToken)
                .ConfigureAwait(false);
        }

        private static String itemPath(String number)
        {
            return Constants.License.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
