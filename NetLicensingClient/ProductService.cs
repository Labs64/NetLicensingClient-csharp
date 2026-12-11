using System;
using System.Collections.Generic;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Product Service.
    /// </summary>
    public partial class ProductService
    {
        /// <summary>
        /// Creates new product object with given properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Product create(Context context, Product newProduct)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Product.ENDPOINT_PATH, newProduct.ToDictionary());
            return new Product(output.items.item[0]);
        }

        /// <summary>
        /// Gets product by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Product get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Product.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Product(output.items.item[0]);
        }

        /// <summary>
        /// Returns all products of a vendor.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<Product> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                parameters.Add(Constants.FILTER, filter);
            } 

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Product.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new Product(i));
        }

        /// <summary>
        /// Updates product properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Product update(Context context, String number, Product updateProduct)
        {
            updateProduct.number = number;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Product.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateProduct.ToDictionary());
            return new Product(output.items.item[0]);
        }

        /// <summary>
        /// Deletes product.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number, bool forceCascade)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.Product.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), Utilities.forceCascadeToDict(forceCascade));
        }

    
        /// <summary>
        /// Finds the discount license template for a promo code of the product.
        /// Pass <paramref name="cartTotal"/> to check the template's minimum cart total.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static LicenseTemplate resolveDiscount(Context context, String productNumber, String promoCode, Decimal? cartTotal = null)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, discountPath(productNumber, promoCode), cartTotalToDict(cartTotal));
            return new LicenseTemplate(output.items.item[0]);
        }

        private static String discountPath(String productNumber, String promoCode)
        {
            return Constants.Product.ENDPOINT_PATH + "/" + Utilities.pathSegment(productNumber) + "/" + Constants.Product.ENDPOINT_PATH_DISCOUNT
                + "/" + Utilities.pathSegment(promoCode) + "/" + Constants.Product.ENDPOINT_PATH_RESOLVE;
        }

        private static Dictionary<String, String> cartTotalToDict(Decimal? cartTotal)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (cartTotal.HasValue)
            {
                parameters[Constants.CART_TOTAL] = Utilities.CheckedDecimalToString(cartTotal);
            }
            return parameters;
        }

}
}
