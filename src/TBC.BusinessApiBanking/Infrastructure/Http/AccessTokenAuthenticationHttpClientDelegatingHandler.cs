using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public class AccessTokenAuthenticationHttpClientDelegatingHandler : DelegatingHandler
    {
        private readonly IAccessTokenService _accessTokenService;

        public AccessTokenAuthenticationHttpClientDelegatingHandler(IAccessTokenService accessTokenService)
        {
            _accessTokenService = accessTokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _accessTokenService.GetToken(cancellationToken).ConfigureAwait(false);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
