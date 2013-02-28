using System.Net;
using JetBrains.Annotations;
using RestSharp;

namespace Resto.Framework.Web
{
    public class UrlShortener
    {
        private const string BitlyLogin = "iiko";
        private const string BitlyApiKey = "R_05bb1ff7ef09a6b2490449f920caea4d";

        [CanBeNull]
        public static string GetBitlyShortUrl([NotNull]string url)
        {
            var client = new RestClient("http://api.bitly.com/v3/");
            var request = new RestRequest("shorten", Method.GET);
            request.AddParameter("login", BitlyLogin);
            request.AddParameter("apiKey", BitlyApiKey);
            request.AddParameter("domain", "j.mp");
            request.AddParameter("longUrl", url);
            request.AddParameter("format", "json");
            request.RootElement = "data";
            var response = client.Execute<ShortenUrlRequestResult>(request);
            return response.ResponseStatus == ResponseStatus.Completed && response.StatusCode == HttpStatusCode.OK
                       ? response.Data.Url
                       : null;
        }

        private class ShortenUrlRequestResult
        {
            public string Url { get; [UsedImplicitly] set; }
        }

    }
}
