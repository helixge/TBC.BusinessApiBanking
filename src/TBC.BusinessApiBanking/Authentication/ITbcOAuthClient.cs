using RestEase;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface ITbcOAuthClient
    {
        [Post]
        Task<TokenApiResponse> GetTokenAsync(
            [Body(BodySerializationMethod.UrlEncoded)] IDictionary<string, string> formData,
            CancellationToken cancellationToken);
    }
}
