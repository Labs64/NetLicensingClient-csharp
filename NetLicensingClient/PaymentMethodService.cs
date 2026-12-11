using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the PaymentMethod Service.
    /// </summary>
    public partial class PaymentMethodService
    {

        /// <summary>
        /// Updates payment method with the given number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static PaymentMethod update(Context context, String number, PaymentMethod newPaymentMethod)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.PaymentMethod.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), newPaymentMethod.ToDictionary());
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>
        /// Gets payment method by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static PaymentMethod get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.PaymentMethod.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>
        /// Returns all payment methods.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<PaymentMethod> list(Context context)
        {
            return list(context, null);
        }

        /// <summary>
        /// Returns the payment methods that match the filter, for example <c>active=true</c>.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<PaymentMethod> list(Context context, String filter)
        {

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.PaymentMethod.ENDPOINT_PATH, Utilities.filterToDict(filter));

            return Utilities.toList(output, i => new PaymentMethod(i));
        }
    }
}
