using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Strategies
{
    public sealed class PixPaymentStrategy : ExactAmountPaymentStrategy
    {
        public override PaymentMethod Method => PaymentMethod.Pix;
    }
}
