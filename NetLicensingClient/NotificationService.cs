using System;
using System.Collections.Generic;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    /// <summary>
    /// C# representation of the Notification Service. See https://netlicensing.io/wiki/restful-api for details.
    /// </summary>
    public partial class NotificationService
    {
        /// <summary>Creates a new notification.</summary>
        public static Notification create(Context context, Notification newNotification)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Notification.ENDPOINT_PATH, newNotification.ToDictionary());
            return new Notification(output.items.item[0]);
        }

        /// <summary>Gets a notification by its number.</summary>
        public static Notification get(Context context, String number)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Notification.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
            return new Notification(output.items.item[0]);
        }

        /// <summary>Returns all notifications of a vendor.</summary>
        public static List<Notification> list(Context context, String filter)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, Constants.Notification.ENDPOINT_PATH, Utilities.filterToDict(filter));
            return Utilities.toList(output, i => new Notification(i));
        }

        /// <summary>Updates notification properties.</summary>
        public static Notification update(Context context, String number, Notification updateNotification)
        {
            updateNotification.number = number;
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.POST, Constants.Notification.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), updateNotification.ToDictionary());
            return new Notification(output.items.item[0]);
        }

        /// <summary>Deletes a notification.</summary>
        public static void delete(Context context, String number)
        {
            NetLicensingAPI.request(context, NetLicensingAPI.Method.DELETE, Constants.Notification.ENDPOINT_PATH + "/" + Utilities.pathSegment(number), null);
        }
    }
}
