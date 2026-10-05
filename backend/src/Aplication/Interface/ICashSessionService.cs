using Aplication.Models.Requests;
using Aplication.Models.Responses;
using Domain.Common;

namespace Aplication.Interface
{
    public interface ICashSessionService
    {
        Task<Result<CashSessionOpenResponse>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest);
        Task<Result<CashSessionCloseResponse>> CloseCashSessionAsync(Guid userId, decimal closingAmount);
    }
}
