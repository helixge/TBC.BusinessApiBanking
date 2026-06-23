using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    internal class AccessTokenService : IAccessTokenService
    {
        private readonly ITbcOAuthClient _oauthClient;

        public AccessTokenService(ITbcOAuthClient oauthClient)
        {
            _oauthClient = oauthClient;
        }

        public async Task<TokenApiResponse> GetToken(string scope, CancellationToken cancellationToken)
        {
            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "client_credentials",
                ["scope"] = scope
            };

            var response = await _oauthClient
                .GetTokenAsync(form, cancellationToken)
                .ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(response?.AccessToken))
            {
                throw new TbcApiException("Access token is missing in the response");
            }

            if (string.Equals(response.TokenType, "bearer", StringComparison.OrdinalIgnoreCase) is false)
            {
                throw new TbcApiException($"Unexpected token type: {response.TokenType}");
            }

            return response;
        }
    }
}
