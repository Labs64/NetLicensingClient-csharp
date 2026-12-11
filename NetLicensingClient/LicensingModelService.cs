using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    /// <summary>
    /// Operations specific to a licensing model. Only the PricingTable model has one.
    /// </summary>
    public class LicensingModelService
    {
        private const String HTML = "text/html";

        /// <summary>
        /// Returns the HTML pricing table of a product module that uses the PricingTable licensing model.
        /// For a product module with another licensing model, NetLicensing answers with status 400 and an HTML message:
        /// the exception's <c>statusCode</c> is 400, its <c>errorId</c> is null, and the HTML is in its message.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static String renderPricingTable(Context context, String productModuleNumber)
        {
            return NetLicensingAPI.requestText(context, Constants.PricingTable.ENDPOINT_PATH, parameters(productModuleNumber), HTML);
        }

        /// <summary>Asynchronous version of <c>renderPricingTable</c>.</summary>
        public static Task<String> renderPricingTableAsync(Context context, String productModuleNumber, CancellationToken cancellationToken = default)
        {
            return NetLicensingAPI.requestTextAsync(context, Constants.PricingTable.ENDPOINT_PATH, parameters(productModuleNumber), HTML, cancellationToken);
        }

        private static Dictionary<String, String> parameters(String productModuleNumber)
        {
            return new Dictionary<String, String> { [Constants.ProductModule.PRODUCT_MODULE_NUMBER] = productModuleNumber };
        }
    }
}
