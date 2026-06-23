using RestEase;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace TBC.BusinessApiBanking
{
    public interface ITbcStatementClient
    {
        [Get("v1/accounts/statements")]
        Task<GetAccountStatementResponse> GetAccountStatementAsync(
            [Query("AccountNumber")] string accountNumber,
            [Query("AccountCurrencyCode")] string accountCurrencyCode,
            [Query("PeriodFrom", Format = "yyyy-MM-dd")] DateTime periodFrom,
            [Query("PeriodTo", Format = "yyyy-MM-dd")] DateTime periodTo,
            CancellationToken cancellationToken);
    }
}
