using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    public partial class ProductModuleService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<ProductModule> createAsync(Context context, String productNumber, ProductModule newProductModule, CancellationToken cancellationToken = default)
        {
            newProductModule.productNumber = productNumber;
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.POST, Constants.ProductModule.ENDPOINT_PATH, newProductModule.ToDictionary(), cancellationToken).ConfigureAwait(false);
            return new ProductModule(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<ProductModule> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.ProductModule.ENDPOINT_PATH + "/" + number, null, cancellationToken).ConfigureAwait(false);
            return new ProductModule(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<List<ProductModule>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.ProductModule.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken).ConfigureAwait(false);
            return Utilities.toList(output, i => new ProductModule(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<ProductModule> updateAsync(Context context, String number, ProductModule updateProductModule, CancellationToken cancellationToken = default)
        {
            updateProductModule.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.POST, Constants.ProductModule.ENDPOINT_PATH + "/" + number, updateProductModule.ToDictionary(), cancellationToken).ConfigureAwait(false);
            return new ProductModule(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, bool forceCascade, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.DELETE, Constants.ProductModule.ENDPOINT_PATH + "/" + number, Utilities.forceCascadeToDict(forceCascade), cancellationToken).ConfigureAwait(false);
        }
    }
}
