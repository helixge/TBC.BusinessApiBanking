using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public class AccessTokenAuthenticationHttpClientDelegatingHandler : DelegatingHandler
    {
        private readonly IAccessTokenService _accessTokenService;
        private readonly string _scope;

        public AccessTokenAuthenticationHttpClientDelegatingHandler(IAccessTokenService accessTokenService, string scope)
        {
            _accessTokenService = accessTokenService;
            _scope = scope;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _accessTokenService.GetToken(_scope, cancellationToken).ConfigureAwait(false);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
