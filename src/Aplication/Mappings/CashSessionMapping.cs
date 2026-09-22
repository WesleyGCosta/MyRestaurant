using Aplication.Models.Responses;
using Domain.Entities;

namespace Aplication.Mappings
{
    internal static class CashSessionMapping
    {
        public static CashSessionOpenResponse ToCashSessionOpenResponse(this CashSession cashSession)
        {
            return new CashSessionOpenResponse(
                cashSession.Id,
                cashSession.OpeningAmount,
                cashSession.OpenedAt
            );
        }

        public static CashSessionCloseResponse ToCashSessionCloseResponse(this CashSession cashSession)
        {
            return new CashSessionCloseResponse(
                cashSession.Id,
                cashSession.OpeningAmount,
                cashSession.ClosingAmount!.Value,
                cashSession.OpenedAt,
                cashSession.ClosedAt!.Value
            );
        }
    }
}
