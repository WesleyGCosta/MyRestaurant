using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Models.Responses
{
    public record ProductResponse(
        Guid Id,
        string Name,
        ProductCategory Category,
        ProductType Type,
        decimal Price,
        string Description,
        ProductUnit Unit
    );
}
