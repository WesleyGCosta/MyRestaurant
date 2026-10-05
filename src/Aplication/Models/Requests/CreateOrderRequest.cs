using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Models.Requests
{
    public record CreateOrderRequest(
        Guid? IdTable,
        OrderStatus Status
        );
}
