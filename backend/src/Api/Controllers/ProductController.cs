using Api.Controllers.Parameters;
using Aplication.Interface;
using Aplication.Interface.Queries;
using Aplication.Models.Requests.Product;
using Aplication.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{

    [ApiController]
    [Authorize]
    [Tags("Products")]
    [Route("api/products")]
    public class ProductController(IProductService productService) : ControllerBase
    {
        [HttpGet("{id:guid}")]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await productService.GetByIdAsync(id, ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
        }

        [HttpGet]
        [ProducesResponseType<IEnumerable<ProductResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await productService.GetAllAsync(ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
        }

        [HttpPost]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(ProductRequest request, CancellationToken ct)
        {
            var result = await productService.AddAsync(request, ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update([FromRoute] UpdateProductRoute route, CancellationToken ct)
        {
            var result = await productService.UpdateAsync(route.Id, route.Request, ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpPatch("{id:guid}/deactivate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        {
            var result = await productService.DeactivateAsync(id, ct);
            return result.IsSuccess
                ? NoContent()
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpPatch("{id:guid}/activate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        {
            var result = await productService.ActivateAsync(id, ct);
            return result.IsSuccess
                ? NoContent()
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
