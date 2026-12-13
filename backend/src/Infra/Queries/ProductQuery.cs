using Application.Interface.Queries;
using Application.Models.Responses;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infra.Queries
{
    public class ProductQuery(DataContext db) : IProductQuery
    {
        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken ct = default) =>
            await db.Products
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new ProductResponse(
                    x.Id,
                    x.Name,
                    x.Category,
                    x.Type,
                    x.Price.Amount,
                    x.Description,
                    x.Unit))
                .ToListAsync(ct);

        public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await db.Products
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new ProductResponse(
                    x.Id,
                    x.Name,
                    x.Category,
                    x.Type,
                    x.Price.Amount,
                    x.Description,
                    x.Unit))
                .FirstOrDefaultAsync(ct);
    }

}

