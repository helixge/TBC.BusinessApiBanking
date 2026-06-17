using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public class BasicAuthenticationHttpClientDelegatingHandler : DelegatingHandler
    {
        private readonly string _clientId;
        private readonly string _clientSecret;

        public BasicAuthenticationHttpClientDelegatingHandler(string clientId, string clientSecret)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var credentialBytes = Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(credentialBytes));

            return base.SendAsync(request, cancellationToken);
        }
    }
}
