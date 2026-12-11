using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class TransactionService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Transaction> createAsync(Context context, Transaction newTransaction, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.Transaction.ENDPOINT_PATH, newTransaction.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Transaction(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Transaction> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new Transaction(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<Transaction>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.Transaction.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new Transaction(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<Transaction> updateAsync(Context context, String number, Transaction updateTransaction, CancellationToken cancellationToken = default)
        {
            updateTransaction.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateTransaction.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Transaction(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>sendOrderConfirmation</c>.</summary>
        public static async Task sendOrderConfirmationAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.GET, orderConfirmationPath(number), null, cancellationToken)
                .ConfigureAwait(false);
        }

        private static String itemPath(String number)
        {
            return Constants.Transaction.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
