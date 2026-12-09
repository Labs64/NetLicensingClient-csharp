using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    public partial class ValidationService
    {
        /// <summary>Asynchronous version of <c>validate</c>.</summary>
        public static Task<ValidationResult> validateAsync(Context context, String number, ValidationParameters validationParameters, CancellationToken cancellationToken = default)
        {
            return validateAsync(context, number, validationParameters, 100000, cancellationToken);
        }

        /// <summary>Asynchronous version of <c>retrieveValidationFile</c>.</summary>
        public static Task<String> retrieveValidationFileAsync(Context context, String number, ValidationParameters validationParameters, CancellationToken cancellationToken = default)
        {
            return NetLicensingAPI.requestXmlAsync(context, NetLicensingAPI.Method.POST, validatePath(number), convertValidationParameters(validationParameters), cancellationToken);
        }

        /// <summary>Asynchronous version of <c>validate</c> with a custom timeout.</summary>
        public static async Task<ValidationResult> validateAsync(Context context, String number, ValidationParameters validationParameters, int timeoutInMilliseconds, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.POST,
                Constants.Licensee.ENDPOINT_PATH + "/" + number + "/" + Constants.Licensee.ENDPOINT_PATH_VALIDATE,
                convertValidationParameters(validationParameters), cancellationToken, timeoutInMilliseconds).ConfigureAwait(false);
            return convertValidationResult(output);
        }
    }
}
