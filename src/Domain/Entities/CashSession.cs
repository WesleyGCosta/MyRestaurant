using Domain.Exceptions;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class CashSession : BaseEntity
    {
        public CashSession(Guid openedBy, decimal openingAmount)
        {
            if(openingAmount < 0)
                throw new BusinessException("O valor inicial não pode ser negativo.", nameof(openingAmount));
            if(openedBy == Guid.Empty)
                throw new BusinessException("O identificador do usuário que abriu a sessão não pode ser vazio.", nameof(openedBy));

            OpenedBy = openedBy;
            OpeningAmount = openingAmount;
            OpenedAt = DateTime.UtcNow;
            
        }
        public DateTime OpenedAt { get; private set; }
        public Guid OpenedBy { get; private set; }
        public decimal OpeningAmount { get; private set; }
        public DateTime? ClosedAt { get; private set; }
        public Guid? ClosedBy { get; private set; }
        public decimal? ClosingAmount { get; private set; }

        [NotMapped]
        public bool IsOpen => ClosedAt is null;

        public void CloseSession(Guid closedBy, decimal closingAmount)
        {
            if (!IsOpen)
                throw new ConflictException("Caixa já está fechada.");
            if (closedBy == Guid.Empty)
                throw new BusinessException("O identificador do usuário que fechou a sessão não pode ser vazio.", nameof(closedBy));
            if (closingAmount < 0)
                throw new BusinessException("O valor final não pode ser negativo.", nameof(closingAmount));

            ClosedAt = DateTime.UtcNow;
            ClosedBy = closedBy;
            ClosingAmount = closingAmount;
        }
    }
}
