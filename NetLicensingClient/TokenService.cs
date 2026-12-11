using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.RestController;
using NetLicensingClient.Entities;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Token Service.
    /// </summary>
    public partial class TokenService
    {
        /// <summary>
        /// Creates a token.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Token create(Context context, Token newToken)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Token.ENDPOINT_PATH, newToken.ToDictionary());
            return new Token(output.items.item[0]);
        }

        /// <summary>
        /// Delete token by number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static void delete(Context context, String number)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.Token.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
        }

        /// <summary>
        /// Gets token by its number.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        public static Token get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Token.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Token(output.items.item[0]);
        }

        public static List<Token> list(Context context, String filter)
        {
            Dictionary<String, String> parameters = new Dictionary<String, String>();
            if (!String.IsNullOrEmpty(filter))
            {
                parameters.Add(Constants.FILTER, filter);
            }

            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Token.ENDPOINT_PATH, parameters);

            return Utilities.toList(output, i => new Token(i));
        }

    }

}
