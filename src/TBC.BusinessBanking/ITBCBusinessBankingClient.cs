using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessBanking
{
    public interface ITBCBusinessBankingClient
    {
        Task<GetAccountStatementResponse> GetAccountStatement(GetAccoutnStatementRequest query, CancellationToken cancellationToken);

        Task<GetAccountMovementsResponse> GetAccountMovements(GetAccountMovementsRequest query, CancellationToken cancellationToken);

        Task<GetAccountMovementByIdResponse> GetAccountMovementById(string id, CancellationToken cancellationToken);
    }
}
