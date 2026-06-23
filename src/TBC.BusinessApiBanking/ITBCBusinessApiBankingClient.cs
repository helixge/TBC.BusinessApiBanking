using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface ITBCBusinessApiBankingClient
    {
        Task<GetAccountStatementResponse> GetAccountStatement(GetAccoutnStatementRequest query, CancellationToken cancellationToken);

        Task<GetAccountMovementsResponse> GetAccountMovements(GetAccountMovementsRequest query, CancellationToken cancellationToken);

        Task<GetAccountMovementByIdResponse> GetAccountMovementById(string id, CancellationToken cancellationToken);

        Task<ImportSingleTransfersResponse> ImportSingleTransfers(ImportSingleTransfersRequest request, CancellationToken cancellationToken);

        Task<ImportBatchTransferResponse> ImportBatchTransfer(ImportBatchTransferRequest request, CancellationToken cancellationToken);

        Task<GetTransferOrderStatusResponse> GetSingleTransferStatus(long transferId, CancellationToken cancellationToken);

        Task<GetTransferOrderStatusResponse> GetBatchTransferStatus(long batchId, CancellationToken cancellationToken);

        Task<GetSingleTransferIdResponse> GetSingleTransferId(string transferExternalId, CancellationToken cancellationToken);

        Task<GetBatchTransferIdResponse> GetBatchTransferId(string batchTransferExternalId, CancellationToken cancellationToken);
    }
}
