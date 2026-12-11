using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class LicenseTemplateService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<LicenseTemplate> createAsync(Context context, String productModuleNumber, LicenseTemplate newLicenseTemplate, CancellationToken cancellationToken = default)
        {
            newLicenseTemplate.productModuleNumber = productModuleNumber;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.LicenseTemplate.ENDPOINT_PATH, newLicenseTemplate.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<LicenseTemplate> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<LicenseTemplate>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.LicenseTemplate.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new LicenseTemplate(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<LicenseTemplate> updateAsync(Context context, String number, LicenseTemplate updateLicenseTemplate, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateLicenseTemplate.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new LicenseTemplate(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, bool forceCascade, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), Utilities.forceCascadeToDict(forceCascade), cancellationToken)
                .ConfigureAwait(false);
        }

        private static String itemPath(String number)
        {
            return Constants.LicenseTemplate.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
