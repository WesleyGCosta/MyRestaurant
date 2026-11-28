using Aplication.Common;
using Aplication.Models.Requests;
using Aplication.Models.Responses;

namespace Aplication.Interface
{
    public interface ICashSessionService
    {
        Task<Result<CashSessionOpenResponse>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest);
        Task<Result<CashSessionCloseResponse>> CloseCashSessionAsync(Guid userId, decimal closingAmount);
    }
}
