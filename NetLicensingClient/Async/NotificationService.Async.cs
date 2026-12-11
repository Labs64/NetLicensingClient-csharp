using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;
using Method = NetLicensingClient.RestController.NetLicensingAPI.Method;

namespace NetLicensingClient
{
    public partial class NotificationService
    {
        /// <summary>Asynchronous version of <c>create</c>.</summary>
        public static async Task<Notification> createAsync(Context context, Notification newNotification, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, Constants.Notification.ENDPOINT_PATH, newNotification.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Notification(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>get</c>.</summary>
        public static async Task<Notification> getAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
            return new Notification(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>list</c>.</summary>
        public static async Task<Page<Notification>> listAsync(Context context, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.GET, Constants.Notification.ENDPOINT_PATH, Utilities.filterToDict(filter), cancellationToken)
                .ConfigureAwait(false);
            return Utilities.toList(output, i => new Notification(i));
        }

        /// <summary>Asynchronous version of <c>update</c>.</summary>
        public static async Task<Notification> updateAsync(Context context, String number, Notification updateNotification, CancellationToken cancellationToken = default)
        {
            updateNotification.number = number;
            netlicensing output = await NetLicensingAPI.requestAsync(
                context, Method.POST, itemPath(number), updateNotification.ToDictionary(), cancellationToken)
                .ConfigureAwait(false);
            return new Notification(output.items.item[0]);
        }

        /// <summary>Asynchronous version of <c>delete</c>.</summary>
        public static async Task deleteAsync(Context context, String number, CancellationToken cancellationToken = default)
        {
            await NetLicensingAPI.requestAsync(
                context, Method.DELETE, itemPath(number), null, cancellationToken)
                .ConfigureAwait(false);
        }

        private static String itemPath(String number)
        {
            return Constants.Notification.ENDPOINT_PATH + "/" + Utilities.pathSegment(number);
        }
    }
}
