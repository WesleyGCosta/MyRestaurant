using Application.Models.Requests.Product;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Parameters
{
    public class UpdateProductRoute
    {
        [FromRoute] public Guid Id { get; set; }
        [FromBody] public ProductUpdateRequest Request { get; set; } = null!;
    }
}
