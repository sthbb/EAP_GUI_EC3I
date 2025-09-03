using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System;
using System.Net.Http;

namespace Nebula.EAP.EC3I.WebApi.ExternalInterface.Client
{
    /// <summary>
    /// 
    /// </summary>
    public class MesClient
    {
        /// <summary>
        /// 
        /// </summary>
        public HttpClient Client { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpClient"></param>
        /// <param name="settings"></param>
        public MesClient(HttpClient httpClient, IOptions<AppSettings> settings)
        {
            httpClient.BaseAddress = new Uri(settings.Value.ExternalUrl.MesUrl);
            httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            httpClient.DefaultRequestHeaders.Add("User-Agent", "HttpClientFactory-MesClient");
            Client = httpClient;
        }
    }
}
