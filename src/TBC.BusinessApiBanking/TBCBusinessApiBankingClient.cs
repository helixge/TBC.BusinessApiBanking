using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    internal class TBCBusinessApiBankingClient : ITBCBusinessApiBankingClient
    {
        private readonly ITbcStatementClient _statementClient;
        private readonly ITbcMovementClient _movementClient;
        private readonly ITbcTransferClient _transferClient;

        public TBCBusinessApiBankingClient(
            ITbcStatementClient statementClient,
            ITbcMovementClient movementClient,
            ITbcTransferClient transferClient)
        {
            _statementClient = statementClient;
            _movementClient = movementClient;
            _transferClient = transferClient;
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

        public Task<ImportSingleTransfersResponse> ImportSingleTransfers(ImportSingleTransfersRequest request, CancellationToken cancellationToken)
            => _transferClient.ImportSingleTransfersAsync(request, cancellationToken);

        public Task<ImportBatchTransferResponse> ImportBatchTransfer(ImportBatchTransferRequest request, CancellationToken cancellationToken)
            => _transferClient.ImportBatchTransferAsync(request, cancellationToken);

        public Task<GetTransferOrderStatusResponse> GetSingleTransferStatus(long transferId, CancellationToken cancellationToken)
            => _transferClient.GetSingleTransferStatusAsync(transferId, cancellationToken);

        public Task<GetTransferOrderStatusResponse> GetBatchTransferStatus(long batchId, CancellationToken cancellationToken)
            => _transferClient.GetBatchTransferStatusAsync(batchId, cancellationToken);

        public Task<GetSingleTransferIdResponse> GetSingleTransferId(string transferExternalId, CancellationToken cancellationToken)
            => _transferClient.GetSingleTransferIdAsync(transferExternalId, cancellationToken);

        public Task<GetBatchTransferIdResponse> GetBatchTransferId(string batchTransferExternalId, CancellationToken cancellationToken)
            => _transferClient.GetBatchTransferIdAsync(batchTransferExternalId, cancellationToken);
    }
}
