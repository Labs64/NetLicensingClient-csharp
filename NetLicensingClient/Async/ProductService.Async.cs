using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class ProductService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Product> createAsync(Context context, Product newProduct, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.Product.ENDPOINT_PATH, newProduct.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Product(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Product> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new Product(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<Product>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.Product.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new Product(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<Product> updateAsync(Context context, String number, Product updateProduct, CancellationToken cancellationToken = default)
        {
            updateProduct.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateProduct.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Product(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, bool forceCascade, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), Utilities.forceCascadeToDict(forceCascade), cancellationToken)
                .ConfigureAwait(false);
        }

        /// <summary>Asynchronous version of <c>resolveDiscount</c>.</summary>
        public static async Task<LicenseTemplate> resolveDiscountAsync(Context context, String productNumber, String promoCode, Decimal? cartTotal = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, discountPath(productNumber, promoCode), cartTotalToDict(cartTotal), cancellationToken)
                .ConfigureAwait(false);
            return new LicenseTemplate(output.items.item[0]);
        }

        private static String itemPath(String number)
        {
            return Constants.Product.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
