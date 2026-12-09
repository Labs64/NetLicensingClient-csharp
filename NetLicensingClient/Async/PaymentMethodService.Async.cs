using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    public partial class PaymentMethodService
    {
        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<PaymentMethod> updateAsync(Context context, String number, PaymentMethod newPaymentMethod, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.POST, Constants.PaymentMethod.ENDPOINT_PATH + "/" + number, newPaymentMethod.ToDictionary(), cancellationToken).ConfigureAwait(false);
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<PaymentMethod> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.PaymentMethod.ENDPOINT_PATH + "/" + number, null, cancellationToken).ConfigureAwait(false);
            return new PaymentMethod(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<List<PaymentMethod>> listAsync(Context context, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.PaymentMethod.ENDPOINT_PATH, null, cancellationToken).ConfigureAwait(false);
            return Utilities.toList(output, i => new PaymentMethod(i));
        }
    }
}
