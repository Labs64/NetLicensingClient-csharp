using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NetLicensingClient.Entities
{
    public class Constants
    {
        internal const String NETLICENSING_VERSION = "2.7.1";
        internal const String CART_TOTAL = "cartTotal";

        internal const String SHOP_PATH = "/app/v2/content/shop.xhtml";
        internal const String ACTIVE = "active";
        internal const String NUMBER = "number";
        internal const String NAME = "name";
        internal const String CASCADE = "forceCascade";
        internal const String PRICE = "price";
        internal const String CURRENCY = "currency";
        internal const String FILTER = "filter";
        internal const String APIKEY_USER = "apiKey";
        internal const String DISCOUNT = "discount";

        public class Vendor
        {
            internal const String TYPE_NAME = "Vendor";
            internal const String VENDOR_NUMBER = "vendorNumber";
        }

        public class Product
        {
            internal const String ENDPOINT_PATH = "product";
            internal const String TYPE_NAME = "Product";
            internal const String ENDPOINT_PATH_DISCOUNT = "discount";
            internal const String ENDPOINT_PATH_RESOLVE = "resolve";
            internal const String PRODUCT_NUMBER = "productNumber";

            public const String LICENSEE_AUTO_CREATE = "licenseeAutoCreate";
            public const String DESCRIPTION = "description";
            public const String LICENSING_INFO = "licensingInfo";
            public const String DISCOUNTS = "discounts";

            public const String PROP_LICENSEE_SECRET_MODE = "licenseeSecretMode";
            public const String PROP_VAT_MODE = "vatMode";

            public class Discount 
            {
                public const String TOTAL_PRICE = "totalPrice";
                public const String AMOUNT_FIX = "amountFix";
                public const String AMOUNT_PERCENT = "amountPercent";
            }
        }

        public class ProductModule
        {
            internal const String ENDPOINT_PATH = "productmodule";
            internal const String TYPE_NAME = "ProductModule";
            internal const String PRODUCT_MODULE_LICENSING_MODEL = "licensingModel";
            internal const String PRODUCT_MODULE_NUMBER = "productModuleNumber";
            [System.Obsolete("licenseeSecretMode belongs to the product: use Product.PROP_LICENSEE_SECRET_MODE, or PROP_NODE_SECRET_MODE for NodeLocked modules")]
            public const String PROP_LICENSEE_SECRET_MODE = "licenseeSecretMode";
            public const String PROP_NODE_SECRET_MODE = "nodeSecretMode";
            public const String NODE_SECRET_MODE_PREDEFINED = "PREDEFINED";
            public const String NODE_SECRET_MODE_CLIENT = "CLIENT";
        }

        public class LicenseTemplate
        {
            internal const String ENDPOINT_PATH = "licensetemplate";
            internal const String TYPE_NAME = "LicenseTemplate";
            internal const String LICENSE_TEMPLATE_NUMBER = "licenseTemplateNumber";
            internal const String LICENSE_TYPE = "licenseType";
            internal const String AUTOMATIC = "automatic";
            internal const String HIDDEN = "hidden";
            internal const String HIDE_LICENSES = "hideLicenses";
            public const String PROP_LICENSEE_SECRET = "licenseeSecret";
        }

        public class Licensee
        {
            internal const String ENDPOINT_PATH = "licensee";
            internal const String TYPE_NAME = "Licensee";
            public const String LICENSEE_NUMBER = "licenseeNumber";
            internal const String ENDPOINT_PATH_VALIDATE = "validate";
            internal const String ENDPOINT_PATH_TRANSFER = "transfer";
            public const String PROP_LICENSEE_NAME = "licenseeName";
            [System.Obsolete("Licensee.PROP_LICENSEE_SECRET is obsolete, use License.PROP_LICENSEE_SECRET instead")]
            public const String PROP_LICENSEE_SECRET = "licenseeSecret";
            public const String PROP_MARKED_FOR_TRANSFER = "markedForTransfer";
            public const String SOURCE_LICENSEE_NUMBER = "sourceLicenseeNumber";
        }

        public class License
        {
            internal const String ENDPOINT_PATH = "license";
            public const String HIDDEN = "hidden";
            public const String LICENSE_NUMBER = "licenseNumber";
            internal const String TYPE_NAME = "License";
            public const String PROP_LICENSEE_SECRET = "licenseeSecret";
        }

        public class Transaction
        {
            internal const String ENDPOINT_PATH = "transaction";
            internal const String TRANSACTION_NUMBER = "transactionNumber";
            internal const String TYPE_NAME = "Transaction";
            internal const String ENDPOINT_PATH_SEND_ORDER_CONFIRMATION = "sendorderconfirmation";
            public const String SOURCE_SHOP_ONLY = "shopOnly";
            public const String GRAND_TOTAL = "grandTotal";
            public const String STATUS = "status";
            public const String SOURCE = "source";
            public const String DATE_CREATED = "datecreated";
            public const String DATE_CLOSED = "dateclosed";
            public const String VAT = "vat";
            public const String VAT_MODE = "vatMode";
            public const String LICENSE_TRANSACTION_JOIN = "licenseTransactionJoin";
        }

        public class PaymentMethod
        {
            internal const String ENDPOINT_PATH = "paymentmethod";
            internal const String TYPE_NAME = "PaymentMethod";
            internal const String TOKEN_NUMBER = "paymentMethodNumber";
        }

        public class Token
        {
            internal const String ENDPOINT_PATH = "token";
            internal const String TYPE_NAME = "Token";
            internal const String TOKEN_NUMBER = "tokenNumber";
            public const String TOKEN_TYPE = "tokenType";
            public const String EXPIRATION_TIME = "expirationTime";
            public const String TOKEN_PROP_EMAIL = "email";
            public const String TOKEN_PROP_VENDORNUMBER = "vendorNumber";
            public const String TOKEN_PROP_SHOP_URL = "shopURL";
            public const String TOKEN_PROP_PRIVATE_KEY = "privateKey";
            public const String TOKEN_PROP_API_KEY_ROLE = "apiKeyRole";

            public const String TYPE_DEFAULT = "DEFAULT";
            public const String TYPE_SHOP = "SHOP";
            public const String TYPE_APIKEY = "APIKEY";
            public const String TYPE_ACTION = "ACTION";

            public const String TOKEN_PROP_ACTION = "action";
            public const String TOKEN_PROP_CUSTOMER_PORTAL_URL = "customerPortalURL";
            public const String TOKEN_PROP_SUCCESS_URL = "successURL";
            public const String TOKEN_PROP_SUCCESS_URL_TITLE = "successURLTitle";
            public const String TOKEN_PROP_CANCEL_URL = "cancelURL";
            public const String TOKEN_PROP_CANCEL_URL_TITLE = "cancelURLTitle";
            public const String TOKEN_PROP_BUNDLE_NUMBER = "bundleNumber";
            public const String TOKEN_PROP_BUNDLE_PRICE = "bundlePrice";
            public const String TOKEN_PROP_PREDEFINED_SHOPPING_ITEM = "predefinedShoppingItem";

            /// <summary>Value of <see cref="TOKEN_PROP_ACTION"/> for an ACTION token that opens the customer portal.</summary>
            public const String ACTION_LICENSEE_LOGIN = "licenseeLogin";
        }

        public class Bundle
        {
            internal const String ENDPOINT_PATH = "bundle";
            internal const String ENDPOINT_PATH_OBTAIN = "obtain";
            internal const String TYPE_NAME = "Bundle";
            internal const String DESCRIPTION = "description";
            internal const String LICENSE_TEMPLATE_NUMBERS = "licenseTemplateNumbers";
            internal const String STALE_LICENSE_TEMPLATE_NUMBERS = "staleLicenseTemplateNumbers";
        }

        public class Notification
        {
            internal const String ENDPOINT_PATH = "notification";
            internal const String TYPE_NAME = "Notification";
            internal const String PROTOCOL = "protocol";
            internal const String EVENTS = "events";
            internal const String ENDPOINT = "endpoint";
            internal const String PAYLOAD = "payload";

            public const String PROTOCOL_WEBHOOK = "WEBHOOK";

            public const String EVENT_LICENSEE_CREATED = "LICENSEE_CREATED";
            public const String EVENT_LICENSE_CREATED = "LICENSE_CREATED";
            public const String EVENT_WARNING_LEVEL_CHANGED = "WARNING_LEVEL_CHANGED";
            public const String EVENT_PAYMENT_TRANSACTION_PROCESSED = "PAYMENT_TRANSACTION_PROCESSED";
        }

        public class Utility
        {
            internal const String ENDPOINT_PATH = "utility";
            internal const String LICENSING_MODELS = "licensingModels";
            internal const String LICENSING_MODELS_PROPERTIES = "LicensingModelProperties";
            internal const String LICENSE_TYPES = "licenseTypes";
            internal const String LICENSE_TYPE = "LicenseType";
            internal const String COUNTRIES = "countries";
            internal const String COUNTRY_TYPE = "Country";
            internal const String CODE = "code";
            internal const String VAT_PERCENT = "vatPercent";
            internal const String IS_EU = "isEu";
            internal const String CURRENCIES = "currencies";
            internal const String CURRENCY_TYPE = "Currency";
        }

        public class Shop
        {
            public const String PROP_SHOP_LICENSE_ID = "shop-license-id";
            public const String PROP_SHOPPING_CART = "shopping-cart";
        }

        public class Validation
        {
            public const String FOR_OFFLINE_USE = "forOfflineUse";
            public const String DRY_RUN = "dryRun";
        }

        public class ValidationResult
        {
            internal const String VALIDATION_RESULT_TYPE = "ProductModuleValidation";
            public const int DEFAULT_TTL_MINUTES = 60 * 24; // 1 day
        }

        public class LicensingModel
        {
            public class TryAndBuy
            {
                public const String NAME = "TryAndBuy";
            }
            public class Rental
            {
                public const String NAME = "Rental";
            }
            public class Subscription
            {
                public const String NAME = "Subscription";
            }
            public class Floating
            {
                public const String NAME = "Floating";
            }
            public class MultiFeature
            {
                public const String NAME = "MultiFeature";
            }
            public class PayPerUse
            {
                public const String NAME = "PayPerUse";
            }
            public class PricingTable
            {
                public const String NAME = "PricingTable";
            }
            public class Quota
            {
                public const String NAME = "Quota";
            }
            public class NodeLocked
            {
                public const String NAME = "NodeLocked";
            }
            public class Discount
            {
                public const String NAME = "Discount";
            }
        }

        public class PricingTable
        {
            internal const String ENDPOINT_PATH = "licensingmodel/PricingTable/render";
        }

        public class Reporting
        {
            internal const String ENDPOINT_PATH = "reporting";

            public const String REQUESTS_DAY = "requests-day";
            public const String LICENSES_REVENUE_DAY = "licenses-revenue-day";
            public const String REVENUE_LICENSE_TYPE = "revenue-license-type";
        }

        public class LicenseType
        {
            public const String FEATURE = "FEATURE";
            public const String TIMEVOLUME = "TIMEVOLUME";
            public const String FLOATING = "FLOATING";
            public const String QUANTITY = "QUANTITY";
        }

        public class TimeVolumePeriod
        {
            public const String DAY = "DAY";
            public const String WEEK = "WEEK";
            public const String MONTH = "MONTH";
            public const String YEAR = "YEAR";
        }

        public class Currency
        {
            public const String EUR = "EUR";
            public const String USD = "USD";
        }

        public class ApiKeyRole
        {
            public const String ROLE_APIKEY_LICENSEE = "ROLE_APIKEY_LICENSEE";
            public const String ROLE_APIKEY_ANALYTICS = "ROLE_APIKEY_ANALYTICS";
            public const String ROLE_APIKEY_OPERATION = "ROLE_APIKEY_OPERATION";
            public const String ROLE_APIKEY_MAINTENANCE = "ROLE_APIKEY_MAINTENANCE";
            public const String ROLE_APIKEY_ADMIN = "ROLE_APIKEY_ADMIN";
        }

        public class TransactionStatus
        {
            public const String PENDING = "PENDING";
            public const String CLOSED = "CLOSED";
        }

        public class TransactionSource
        {
            public const String SHOP = "SHOP";
            public const String AUTO_LICENSE_CREATE = "AUTO_LICENSE_CREATE";
            public const String AUTO_LICENSE_UPDATE = "AUTO_LICENSE_UPDATE";
            public const String AUTO_LICENSE_DELETE = "AUTO_LICENSE_DELETE";
            public const String AUTO_LICENSEE_CREATE = "AUTO_LICENSEE_CREATE";
            public const String AUTO_LICENSEE_DELETE = "AUTO_LICENSEE_DELETE";
            public const String AUTO_LICENSEE_VALIDATE = "AUTO_LICENSEE_VALIDATE";
            public const String AUTO_LICENSETEMPLATE_DELETE = "AUTO_LICENSETEMPLATE_DELETE";
            public const String AUTO_PRODUCTMODULE_DELETE = "AUTO_PRODUCTMODULE_DELETE";
            public const String AUTO_PRODUCT_DELETE = "AUTO_PRODUCT_DELETE";
            public const String AUTO_LICENSES_TRANSFER = "AUTO_LICENSES_TRANSFER";
            public const String SUBSCRIPTION_UPDATE = "SUBSCRIPTION_UPDATE";
            public const String RECURRING_PAYMENT = "RECURRING_PAYMENT";
            public const String CANCEL_RECURRING_PAYMENT = "CANCEL_RECURRING_PAYMENT";
            public const String OBTAIN_BUNDLE = "OBTAIN_BUNDLE";
        }

        /// <summary>Numbers of the payment methods.</summary>
        public class PaymentMethodType
        {
            public const String NULL = "NULL";
            public const String PAYPAL = "PAYPAL";
            public const String PAYPAL_SANDBOX = "PAYPAL_SANDBOX";
            public const String STRIPE = "STRIPE";
            public const String STRIPE_TESTING = "STRIPE_TESTING";
        }

        public class WarningLevel
        {
            public const String GREEN = "GREEN";
            public const String YELLOW = "YELLOW";
            public const String RED = "RED";
        }
    }
}
