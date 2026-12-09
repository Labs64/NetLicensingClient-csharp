using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    public partial class UtilityService
    {
        /// <summary>Asynchronous version of <c>listLicenseTypes</c>.</summary>
        public static async Task<List<String>> listLicenseTypesAsync(Context context, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.LICENSE_TYPES, null, cancellationToken).ConfigureAwait(false);
            return namesOfType(output, Constants.Utility.LICENSE_TYPE);
        }

        /// <summary>Asynchronous version of <c>listLicensingModels</c>.</summary>
        public static async Task<List<String>> listLicensingModelsAsync(Context context, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, Constants.Utility.ENDPOINT_PATH + "/" + Constants.Utility.LICENSING_MODELS, null, cancellationToken).ConfigureAwait(false);
            return namesOfType(output, Constants.Utility.LICENSING_MODELS_PROPERTIES);
        }

        private static List<String> namesOfType(netlicensing output, String type)
        {
            List<String> names = new List<String>();
            if (output.items.item != null)
            {
                foreach (item i in output.items.item)
                {
                    if (type.Equals(i.type))
                    {
                        foreach (property p in i.property)
                        {
                            if (p.name == Constants.NAME)
                            {
                                names.Add(p.Value);
                            }
                        }
                    }
                }
            }
            return names;
        }
    }
}
