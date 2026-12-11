using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class PaymentMethodService
    {
        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<PaymentMethod> updateAsync(Context context, String number, PaymentMethod newPaymentMethod, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), newPaymentMethod.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<PaymentMethod> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<PaymentMethod>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.PaymentMethod.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new PaymentMethod(i));
        }

        private static String itemPath(String number)
        {
            return Constants.PaymentMethod.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
