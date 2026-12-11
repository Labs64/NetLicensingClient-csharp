using System;
using System.Collections.Generic;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Transaction Service.
    /// </summary>
    public partial class TransactionService
    {

        /// <summary>
        /// Creates new transaction object with given properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Transaction create(Context context, Transaction newTransaction)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Transaction.ENDPOINT_PATH, newTransaction.ToDictionary());
            return new Transaction(output.items.item[0]);
        }

        /// <summary>
        /// Gets transaction by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Transaction get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Transaction.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Transaction(output.items.item[0]);
        }

        /// <summary>
        /// Returns all transactions of a vendor.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static List<Transaction> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                parameters.Add(Constants.FILTER, filter);
            } 

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Transaction.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new Transaction(i));
        }

        /// <summary>
        /// Updates transactions properties.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Transaction update(Context context, String number, Transaction updateTransaction)
        {
            updateTransaction.number = number;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Transaction.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateTransaction.ToDictionary());
            return new Transaction(output.items.item[0]);
        }

        /// <summary>
        /// Sends the order confirmation e-mail for the transaction to the customer.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void sendOrderConfirmation(Context context, String number)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, orderConfirmationPath(number), null);
        }

        private static String orderConfirmationPath(String number)
        {
            return Constants.Transaction.ENDPOINT_PATH + "/" + Utilities.pathSegment(number) + "/" + Constants.Transaction.ENDPOINT_PATH_SEND_ORDER_CONFIRMATION;
        }
    }
}
