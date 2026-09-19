using Aplication.Requests;
using Domain.Common;
using Domain.Entities;

namespace Aplication.Interface
{
    public interface ICashSessionService
    {
        Task<Result<CashSession>> OpenCashSessionAsync(Guid userId, OpenCashSessionRequest openCashSessionRequest);
        Task CloseCashSessionAsync(Guid userId, decimal closingAmount);
    }
}
