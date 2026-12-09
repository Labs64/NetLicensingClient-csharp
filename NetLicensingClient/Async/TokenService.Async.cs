using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    public partial class TokenService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Token> createAsync(Context context, Token newToken, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.POST, Constants.Token.ENDPOINT_PATH, newToken.ToDictionary(), cancellationToken).ConfigureAwait(false);
            return new Token(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Token> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.Token.ENDPOINT_PATH + "/" + number, null, cancellationToken).ConfigureAwait(false);
            return new Token(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<List<Token>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.Token.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken).ConfigureAwait(false);
            return Utilities.toList(output, i => new Token(i));
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.DELETE, Constants.Token.ENDPOINT_PATH + "/" + number, null, cancellationToken).ConfigureAwait(false);
        }
    }
}
