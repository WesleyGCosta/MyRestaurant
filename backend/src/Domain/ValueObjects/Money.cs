using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class Money
    {
        public decimal Amount { get; private set; }

        public Money(decimal amount)
        {
            if (amount < 0)
                throw new BusinessException("O valor monetário não pode ser negativo.", nameof(Amount));
            Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static Money Zero => new(0);
    }
}
