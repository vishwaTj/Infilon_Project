using System;
using System.Net.Http;
using System.Net.Http.Headers;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Domain.Services
{
    ///<summary>
    /// A service to create the HttpClient. 
    ///</summary>
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService(HttpClient client)
        {
            //The HTTP client is configured in the constructor.
            //Client = client;
            //Client.BaseAddress = new Uri(UriPath.BaseUri);
            //Client.DefaultRequestHeaders.Accept.Add(new
            //    MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));

            Client = client;

            var apiKey = Environment.GetEnvironmentVariable("SOLAR_SYSTEM_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Solar System API key is missing. Set SOLAR_SYSTEM_API_KEY.");
            }

            Client.BaseAddress = new Uri(UriPath.BaseUri);

            Client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));

            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

        }
    }
}
