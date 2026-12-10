using Application.Interface;
using Application.Models.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    [Tags("Tables")]
    [Route("api/tables")]
    public class TableController(ITableService tableService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await tableService.GetAllAsync();
            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await tableService.GetByIdAsync(id, ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var result = await tableService.AddAsync(ct);
            return result.IsFailure
                ? Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest)
                : CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut]
        public async Task<IActionResult> Update(TableUpdateRequest request, CancellationToken ct)
        {
            var result = await tableService.UpdateAsync(request, ct);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var result = await tableService.DeleteAsync(id, ct);
            return result.IsSuccess
                ? NoContent()
                : Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }
}
