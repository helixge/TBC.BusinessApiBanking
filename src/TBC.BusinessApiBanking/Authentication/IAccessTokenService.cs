using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface IAccessTokenService
    {
        Task<TokenApiResponse> GetToken(CancellationToken cancellationToken);
    }
}
