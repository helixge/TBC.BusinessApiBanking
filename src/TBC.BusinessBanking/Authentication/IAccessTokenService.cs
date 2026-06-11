using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessBanking
{
    public interface IAccessTokenService
    {
        Task<TokenApiResponse> GetToken(CancellationToken cancellationToken);
    }
}
