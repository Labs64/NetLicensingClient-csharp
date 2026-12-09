using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NetLicensingClient.RestController;

namespace NetLicensingClient.Entities
{
    /// <summary>
    /// Notifies an external system about events.
    /// See https://netlicensing.io/wiki/restful-api for details.
    /// </summary>
    public class Notification : BaseEntity
    {
        /// <summary>Notification name.</summary>
        public String name { get; set; }

        /// <summary>Delivery protocol, e.g. <see cref="Constants.Notification.PROTOCOL_WEBHOOK"/>.</summary>
        public String protocol { get; set; }

        /// <summary>
        /// Events that trigger the notification, see the EVENT_ constants in <see cref="Constants.Notification"/>.
        /// Not sent if null.
        /// </summary>
        public List<String> events { get; set; }

        /// <summary>Target URL of a webhook.</summary>
        public String endpoint { get; set; }

        /// <summary>Payload of the notification.</summary>
        public String payload { get; set; }

        /// <summary>Custom properties of the notification.</summary>
        public Dictionary<String, String> notificationProperties { get; private set; }

        /// <summary>Creates an empty notification.</summary>
        public Notification()
        {
            notificationProperties = new Dictionary<String, String>();
        }

        // construct from REST response item
        internal Notification(item source)
        {
            if (!Constants.Notification.TYPE_NAME.Equals(source.type))
            {
                throw new NetLicensingException(String.Format("Wrong object type '{0}', expected '{1}'", source.type ?? "<null>", Constants.Notification.TYPE_NAME));
            }
            notificationProperties = new Dictionary<String, String>();
            foreach (property p in source.property)
            {
                switch (p.name)
                {
                    case Constants.NAME:
                        name = p.Value;
                        break;
                    case Constants.Notification.PROTOCOL:
                        protocol = p.Value;
                        break;
                    case Constants.Notification.EVENTS:
                        events = Utilities.splitList(p.Value);
                        break;
                    case Constants.Notification.ENDPOINT:
                        endpoint = p.Value;
                        break;
                    case Constants.Notification.PAYLOAD:
                        payload = p.Value;
                        break;
                    default:
                        if (!base.setFromProperty(p)) // Not BaseEntity property?
                        {
                            notificationProperties[p.name] = p.Value;
                        }
                        break;
                }
            }
        }

        /// <inheritdoc/>
        public override String ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Constants.Notification.TYPE_NAME).Append("[").Append(base.ToString());
            foreach (KeyValuePair<String, String> prop in ToDictionary().Where(p => p.Key != Constants.NUMBER && p.Key != Constants.ACTIVE))
            {
                sb.Append(", ").Append(prop.Key).Append("=").Append(prop.Value);
            }
            sb.Append("]");
            return sb.ToString();
        }

        internal new Dictionary<String, String> ToDictionary()
        {
            Dictionary<String, String> dict = base.ToDictionary();
            if (name != null) dict[Constants.NAME] = name;
            if (protocol != null) dict[Constants.Notification.PROTOCOL] = protocol;
            if (events != null) dict[Constants.Notification.EVENTS] = String.Join(",", events);
            if (endpoint != null) dict[Constants.Notification.ENDPOINT] = endpoint;
            if (payload != null) dict[Constants.Notification.PAYLOAD] = payload;
            foreach (KeyValuePair<String, String> prop in notificationProperties)
            {
                dict[prop.Key] = prop.Value;
            }
            return dict;
        }
    }
}
