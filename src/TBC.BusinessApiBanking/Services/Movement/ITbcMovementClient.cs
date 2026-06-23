using RestEase;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface ITbcMovementClient
    {
        [Get("v1/accounts/movements")]
        Task<GetAccountMovementsResponse> GetAccountMovementsAsync(
            [Query("AccountNumber")] string accountNumber,
            [Query("AccountCurrencyCode")] string accountCurrencyCode,
            [Query("PeriodFrom", Format = "yyyy-MM-dd")] DateTime? periodFrom,
            [Query("PeriodTo", Format = "yyyy-MM-dd")] DateTime? periodTo,
            [Query("LastMovementTimeStamp", Format = "yyyy-MM-ddTHH:mm:ss")] DateTime? lastMovementTimeStamp,
            [Query("PageIndex")] int? pageIndex,
            [Query("PageSize")] int? pageSize,
            CancellationToken cancellationToken);

        [Get("v1/accounts/movements/{id}")]
        Task<GetAccountMovementByIdResponse> GetAccountMovementByIdAsync(
            [Path("id")] string id,
            CancellationToken cancellationToken);
    }
}
