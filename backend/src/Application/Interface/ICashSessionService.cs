using Application.Common;
using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interface
{
    public interface ICashSessionService
    {
        Task<Result<CashSessionOpenResponse>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest);
        Task<Result<CashSessionCloseResponse>> CloseCashSessionAsync(Guid userId, decimal closingAmount);
    }
}
