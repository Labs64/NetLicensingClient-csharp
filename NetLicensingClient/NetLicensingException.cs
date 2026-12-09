using System;

namespace NetLicensingClient
{
    /// <summary>
    /// Thrown when a request fails: NetLicensing rejected it, the server could not be reached, or the response was invalid.
    /// </summary>
    public class NetLicensingException : Exception
    {
        /// <summary>
        /// HTTP status code of the response, or null if there was no response (for example a network error).
        /// NetLicensing answers most errors with 400, including requests for entities that do not exist.
        /// </summary>
        public int? statusCode { get; internal set; }

        /// <summary>
        /// Id of the first error NetLicensing reported, for example <c>NotFoundException</c> or <c>MalformedRequestException</c>.
        /// Null if the response held no NetLicensing error.
        /// </summary>
        public String errorId { get; internal set; }

        /// <summary>Creates an exception with a message.</summary>
        public NetLicensingException(string message) : base(message) { }

        /// <summary>Creates an exception with a message and its cause.</summary>
        public NetLicensingException(string message, Exception innerException) :
            base(message, innerException) { }
    }
}
