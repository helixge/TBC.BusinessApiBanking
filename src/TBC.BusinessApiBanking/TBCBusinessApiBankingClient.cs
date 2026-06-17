using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    internal class TBCBusinessApiBankingClient : ITBCBusinessApiBankingClient
    {
        private readonly ITbcStatementClient _statementClient;
        private readonly ITbcMovementClient _movementClient;

        public TBCBusinessApiBankingClient(
            ITbcStatementClient statementClient,
            ITbcMovementClient movementClient)
        {
            _statementClient = statementClient;
            _movementClient = movementClient;
        }

        public Task<GetAccountStatementResponse> GetAccountStatement(GetAccoutnStatementRequest query, CancellationToken cancellationToken)
            => _statementClient.GetAccountStatementAsync(
                query.AccountNumber,
                query.AccountCurrencyCode,
                query.PeriodFrom,
                query.PeriodTo,
                cancellationToken);

        public Task<GetAccountMovementsResponse> GetAccountMovements(GetAccountMovementsRequest query, CancellationToken cancellationToken)
            => _movementClient.GetAccountMovementsAsync(
                query.AccountNumber,
                query.AccountCurrencyCode,
                query.PeriodFrom,
                query.PeriodTo,
                query.LastMovementTimeStamp,
                query.PageIndex,
                query.PageSize,
                cancellationToken);

        public Task<GetAccountMovementByIdResponse> GetAccountMovementById(string id, CancellationToken cancellationToken)
            => _movementClient.GetAccountMovementByIdAsync(id, cancellationToken);
    }
}
