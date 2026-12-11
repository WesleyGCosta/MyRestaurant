using Application.Common;
using Application.Interface;
using Application.Interface.Queries;
using Application.Mappings;
using Application.Models.Requests.Product;
using Application.Models.Responses;
using Domain.Interfaces;

namespace Application.Services
{
    internal class ProductService(IProductRepository productRepository, IProductQuery productQuery, IUnitOfWork unitOfWork) : IProductService
    {
        private const string ProductNotFoundMessage = "Produto não encontrado";

        public async Task<Result<ProductResponse>> ActivateAsync(Guid id, CancellationToken ct = default)
        {
            var product = await productRepository.GetByIdAsync(id, ct);
            if (product is null)
                return Result<ProductResponse>.Failure(ProductNotFoundMessage);

            product.Activate();
            await unitOfWork.CommitAsync(ct);
            return Result<ProductResponse>.Success(product.ToResponse());
        }

        public async Task<Result<ProductResponse>> AddAsync(ProductRequest request, CancellationToken ct = default)
        {
            var product = request.ToEntity();
            await productRepository.AddAsync(product, ct);
            await unitOfWork.CommitAsync(ct);
            return Result<ProductResponse>.Success(product.ToResponse());
        }

        public async Task<Result<ProductResponse>> DeactivateAsync(Guid id, CancellationToken ct = default)
        {
            var product = await productRepository.GetByIdAsync(id, ct);
            if (product is null)
                return Result<ProductResponse>.Failure(ProductNotFoundMessage);

            product.Deactivate();
            await unitOfWork.CommitAsync(ct);
            return Result<ProductResponse>.Success();
        }

        public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken ct = default)
        {
            var products =  await productQuery.GetAllAsync(ct);
            return Result<IEnumerable<ProductResponse>>.Success(products);
        }

        public async Task<Result<ProductResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var product = await productQuery.GetByIdAsync(id, ct);
            return product is null
                ? Result<ProductResponse>.Failure(ProductNotFoundMessage)
                : Result<ProductResponse>.Success(product);
        }

        public async Task<Result<ProductResponse>> UpdateAsync(Guid id,ProductUpdateRequest request, CancellationToken ct = default)
        {
            var product = await productRepository.GetByIdAsync(id, ct);
            if (product is null)
                return Result<ProductResponse>.Failure(ProductNotFoundMessage);

            product.Rename(request.Name);
            product.MoveToCategory(request.Category);
            product.Reprice(request.Price);
            product.UpdateDescription(request.Description);
            product.MoveToUnit(request.Unit);

            await unitOfWork.CommitAsync(ct);
            return Result<ProductResponse>.Success(product.ToResponse());
        }
    }
}
