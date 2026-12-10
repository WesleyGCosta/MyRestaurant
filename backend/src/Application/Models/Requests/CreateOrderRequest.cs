using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models.Requests
{
    public record CreateOrderRequest(
        Guid? IdTable,
        OrderStatus Status
        );
}
