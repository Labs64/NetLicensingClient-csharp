using System;
using System.Threading;
using System.Threading.Tasks;
using NetLicensingClient.Entities;
using NetLicensingClient.RestController;

namespace NetLicensingClient
{
    /// <summary>
    /// Chart reports about the vendor account.
    /// </summary>
    public class ReportingService
    {
        /// <summary>
        /// Returns a chart report. Use a name from <see cref="Constants.Reporting"/>.
        /// </summary>
        /// <exception cref="NetLicensingException">The request fails or NetLicensing rejects it.</exception>
        /// <param name="context">Context with vendor credentials or an API key with the <c>ROLE_APIKEY_ANALYTICS</c> role.</param>
        /// <param name="reportName">Name of the report, for example <see cref="Constants.Reporting.REQUESTS_DAY"/>.</param>
        /// <param name="filter">
        /// Optional <c>;</c>-separated <c>key=value</c> pairs, for example <c>start=1764547200000;end=1767225599000;unit=day</c>.
        /// <c>start</c> and <c>end</c> are Unix timestamps in milliseconds.
        /// </param>
        /// <returns>
        /// The chart. Each named list of the response is an entry, for example <c>report["Properties"]["unit"].value</c>.
        /// Data series hold a JSON array of points in their <c>data</c> property.
        /// </returns>
        public static Composition getReport(Context context, String reportName, String filter = null)
        {
            netlicensing output = NetLicensingAPI.request(context, NetLicensingAPI.Method.GET, path(reportName), Utilities.filterToDict(filter));
            return toReport(output);
        }

        /// <summary>Asynchronous version of <c>getReport</c>.</summary>
        public static async Task<Composition> getReportAsync(Context context, String reportName, String filter = null, CancellationToken cancellationToken = default)
        {
            netlicensing output = await NetLicensingAPI.requestAsync(context, NetLicensingAPI.Method.GET, path(reportName), Utilities.filterToDict(filter), cancellationToken).ConfigureAwait(false);
            return toReport(output);
        }

        private static String path(String reportName)
        {
            return Constants.Reporting.ENDPOINT_PATH + "/" + Utilities.pathSegment(reportName);
        }

        private static Composition toReport(netlicensing output)
        {
            item chart = output.items.item[0];
            return Composition.fromProperties(chart.property, chart.list);
        }
    }
}
