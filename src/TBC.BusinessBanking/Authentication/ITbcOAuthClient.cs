using RestEase;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessBanking
{
    public interface ITbcOAuthClient
    {
        [Post]
        Task<TokenApiResponse> GetTokenAsync(
            [Body(BodySerializationMethod.UrlEncoded)] IDictionary<string, string> formData,
            CancellationToken cancellationToken);
    }
}
