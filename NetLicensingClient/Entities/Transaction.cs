using System;
using System.Collections.Generic;
using System.Text;

namespace NetLicensingClient.Entities
{
    /// <summary>
    /// Represents Transaction. See NetLicensingAPI JavaDoc for details:
    /// https://go.netlicensing.io/javadoc/v2/com/labs64/netlicensing/domain/entity/Transaction.html
    /// </summary>
    public class Transaction : BaseEntity
    {
        private static readonly HashSet<String> readOnlyProperties = new HashSet<String>
        {
            Constants.Transaction.DATE_CREATED,
            Constants.Transaction.DATE_CLOSED,
            "inUse"
        };
        /// <summary>
        /// Custom properties of the transaction. See NetLicensingAPI JavaDoc for details:
        /// https://go.netlicensing.io/javadoc/v2/com/labs64/netlicensing/domain/entity/Transaction.html
        /// </summary>
        public Dictionary<String, String> transactionProperties { get; private set; }

        // default constructor
        public Transaction ()
        {
            transactionProperties = new Dictionary<String, String>();
        }

        // construct from REST response item
        internal Transaction(item source)
        {
            if (!Constants.Transaction.TYPE_NAME.Equals(source.type))
            {
                throw new NetLicensingException(String.Format("Wrong object type '{0}', expected '{1}'", (source.type != null) ? source.type : "<null>", Constants.Transaction.TYPE_NAME));
            }
            transactionProperties = new Dictionary<String, String>();
            foreach (property p in source.property)
            {
                if (!base.setFromProperty(p)) // Not BaseEntity property?
                {
                    // custom property
                    if (!transactionProperties.ContainsKey(p.name))
                    {
                        transactionProperties.Add(p.name, p.Value);
                    }
                }
            }
        }


        public override String ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Constants.Transaction.TYPE_NAME);
            sb.Append("[");
            sb.Append(base.ToString());
            foreach (KeyValuePair<String, String> prop in transactionProperties)
            {
                sb.Append(", ");
                sb.Append(prop.Key);
                sb.Append("=");
                sb.Append(prop.Value);
            }
            sb.Append("]");
            return sb.ToString();
        }

        /// <summary>
        /// PENDING or CLOSED.
        /// </summary>
        public String status
        {
            get { return PropertyValues.Text(transactionProperties, "status"); }
            set { PropertyValues.Set(transactionProperties, "status", value); }
        }

        /// <summary>
        /// Source of the transaction.
        /// </summary>
        public String source
        {
            get { return PropertyValues.Text(transactionProperties, "source"); }
            set { PropertyValues.Set(transactionProperties, "source", value); }
        }

        /// <summary>
        /// Grand total.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public Decimal? grandTotal
        {
            get { return PropertyValues.Decimal(transactionProperties, "grandTotal"); }
            set { PropertyValues.Set(transactionProperties, "grandTotal", value); }
        }

        /// <summary>
        /// Discount.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public Decimal? discount
        {
            get { return PropertyValues.Decimal(transactionProperties, "discount"); }
            set { PropertyValues.Set(transactionProperties, "discount", value); }
        }

        /// <summary>
        /// Currency of the amounts.
        /// </summary>
        public String currency
        {
            get { return PropertyValues.Text(transactionProperties, "currency"); }
            set { PropertyValues.Set(transactionProperties, "currency", value); }
        }

        /// <summary>
        /// Payment method, stored with the transaction.
        /// </summary>
        public String paymentMethod
        {
            get { return PropertyValues.Text(transactionProperties, "paymentMethod"); }
            set { PropertyValues.Set(transactionProperties, "paymentMethod", value); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Creation time.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public DateTimeOffset? dateCreated
        {
            get { return PropertyValues.Date(transactionProperties, "datecreated"); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Closing time.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public DateTimeOffset? dateClosed
        {
            get { return PropertyValues.Date(transactionProperties, "dateclosed"); }
        }

        /// <summary>
        /// Read-only, set by NetLicensing. Whether licenses refer to the transaction.
        /// </summary>
        /// <exception cref="NetLicensingException">On reading, when the stored text does not parse.</exception>
        public Boolean? inUse
        {
            get { return PropertyValues.Boolean(transactionProperties, "inUse"); }
        }

        internal new Dictionary<String, String> ToDictionary()
        {
            Dictionary<String, String> dict = base.ToDictionary();
            foreach (KeyValuePair<String, String> prop in transactionProperties)
            {
                // NetLicensing sets the created and closed dates
                if (readOnlyProperties.Contains(prop.Key)) continue;
                dict[prop.Key] = prop.Value;
            }
            return dict;
        }
    }
}

