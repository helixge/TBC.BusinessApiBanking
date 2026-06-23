// Copyright (C) TBC Bank. All Rights Reserved.

using RestEase;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface ITbcTransferClient
    {
        [Post("v1/transfers/single")]
        Task<ImportSingleTransfersResponse> ImportSingleTransfersAsync(
            [Body] ImportSingleTransfersRequest request,
            CancellationToken cancellationToken);

        [Post("v1/transfers/batch")]
        Task<ImportBatchTransferResponse> ImportBatchTransferAsync(
            [Body] ImportBatchTransferRequest request,
            CancellationToken cancellationToken);

        [Get("v1/transfers/single/{transferId}/status")]
        Task<GetTransferOrderStatusResponse> GetSingleTransferStatusAsync(
            [Path("transferId")] long transferId,
            CancellationToken cancellationToken);

        [Get("v1/transfers/batch/{batchId}/status")]
        Task<GetTransferOrderStatusResponse> GetBatchTransferStatusAsync(
            [Path("batchId")] long batchId,
            CancellationToken cancellationToken);

        [Get("v1/transfers/single/{transferExternalId}")]
        Task<GetSingleTransferIdResponse> GetSingleTransferIdAsync(
            [Path("transferExternalId")] string transferExternalId,
            CancellationToken cancellationToken);

        [Get("v1/transfers/batch/{batchTransferExternalId}")]
        Task<GetBatchTransferIdResponse> GetBatchTransferIdAsync(
            [Path("batchTransferExternalId")] string batchTransferExternalId,
            CancellationToken cancellationToken);
    }
}
