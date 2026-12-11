using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class LicenseeService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Licensee> createAsync(Context context, String productNumber, Licensee newLicensee, CancellationToken cancellationToken = default)
        {
            newLicensee.productNumber = productNumber;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.Licensee.ENDPOINT_PATH, newLicensee.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Licensee(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Licensee> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new Licensee(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<Licensee>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.Licensee.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new Licensee(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<Licensee> updateAsync(Context context, String number, Licensee updateLicensee, CancellationToken cancellationToken = default)
        {
            updateLicensee.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateLicensee.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Licensee(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, bool forceCascade, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), Utilities.forceCascadeToDict(forceCascade), cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>Asynchronous version of <c>validate</c>.</summary>
        public static Task<ValidationResult> validateAsync(Context context, String number, ValidationParameters validationParameters, CancellationToken cancellationToken = default)
        {
            return ValidationService.validateAsync(context, number, validationParameters, cancellationToken);
        }

        /// <summary>Asynchronous version of <c>validate</c> with a custom timeout.</summary>
        public static Task<ValidationResult> validateAsync(Context context, String number, ValidationParameters validationParameters, int timeoutInMilliseconds, CancellationToken cancellationToken = default)
        {
            return ValidationService.validateAsync(context, number, validationParameters, timeoutInMilliseconds, cancellationToken);
        }

        /// <summary>Asynchronous version of <c>transfer</c>.</summary>
        public static async Task transferAsync(Context context, String number, String sourceLicenseeNumber, CancellationToken cancellationToken = default)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(sourceLicenseeNumber))
            {
                parameters.Add(Constants.Licensee.SOURCE_LICENSEE_NUMBER, sourceLicenseeNumber);
            }
            await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number) + "/" + Constants.Licensee.ENDPOINT_PATH_TRANSFER, parameters, cancellationToken)
                .ConfigureAwait(false);
        }

        private static String itemPath(String number)
        {
            return Constants.Licensee.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
