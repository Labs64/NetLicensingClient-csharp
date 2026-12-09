using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using System;
using System.Collections.Generic;

namespace NetLicensingClient
{
    public partial class ValidationService
    {
        public static ValidationResult validate(Context context, String number, ValidationParameters validationParameters, int timeoutInMilliseconds = 100000)
        {
            return convertValidationResult(requestValidation(context, number, validationParameters, timeoutInMilliseconds));
        }

        /// <summary>
        /// Checks a validation file from <see cref="retrieveValidationFile"/> without a connection. The file must carry
        /// one valid signature for <c>context.publicKey</c>; otherwise <see cref="NetLicensingException"/> is thrown.
        /// </summary>
        public static ValidationResult validateOffline(Context context, string validationFile)
        {
            NetLicensingAPI.verifySignature(validationFile, context.publicKey);
            return convertValidationResult(NetLicensingAPI.parse(validationFile));
        }

        /// <summary>
        /// Validates the licensee and returns the response as XML, unchanged, so that it can be stored and checked later
        /// with <see cref="validateOffline"/>. Call <c>setForOfflineUse(true)</c> on the parameters to get a signed file.
        /// If the context has a public key and an API key, the signature is checked before the file is returned.
        /// </summary>
        public static String retrieveValidationFile(Context context, String number, ValidationParameters validationParameters)
        {
            return NetLicensingAPI.requestXml(context, NetLicensingAPI.Method.POST, validatePath(number), convertValidationParameters(validationParameters));
        }

        internal static netlicensing requestValidation(Context context, String number, ValidationParameters validationParameters, int timeoutInMilliseconds = 100000)
        {
            Dictionary<String, String> parameters = convertValidationParameters(validationParameters);

            return NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, validatePath(number), parameters, timeoutInMilliseconds);
        }

        private static String validatePath(String number)
        {
            return Constants.Licensee.ENDPOINT_PATH + "/" + number + "/" + Constants.Licensee.ENDPOINT_PATH_VALIDATE;
        }

        internal static ValidationResult convertValidationResult(netlicensing validationFile)
        {
            return (validationFile != null) ? new ValidationResult(validationFile) : null;
        }

        internal static Dictionary<String, String> convertValidationParameters(ValidationParameters validationParameters)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();

            if (!String.IsNullOrEmpty(validationParameters.getProductNumber()))
            {
                parameters.Add(Constants.Product.PRODUCT_NUMBER, validationParameters.getProductNumber());
            }

            if (validationParameters.isForOfflineUse())
            {
                parameters.Add(Constants.Validation.FOR_OFFLINE_USE, "true");
            }

            if (validationParameters.isDryRun())
            {
                parameters.Add(Constants.Validation.DRY_RUN, "true");
            }

            foreach (KeyValuePair<String, String> property in validationParameters.getLicenseeProperties())
            {
                if (!String.IsNullOrEmpty(property.Key))
                {
                    parameters.Add(property.Key, property.Value);
                }
            }

            int pmIndex = 0;
            foreach (KeyValuePair<String, Dictionary<String, String>> productModuleValidationParams in validationParameters.getParameters())
            {
                parameters.Add(Constants.ProductModule.PRODUCT_MODULE_NUMBER + pmIndex, productModuleValidationParams.Key);
                foreach (KeyValuePair<String, String> param in productModuleValidationParams.Value)
                {
                    parameters.Add(param.Key + pmIndex, param.Value);
                }
                pmIndex++;
            }

            return parameters;
        }
    }
}
