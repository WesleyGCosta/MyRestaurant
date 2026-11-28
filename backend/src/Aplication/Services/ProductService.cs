using Aplication.Common;
using Aplication.Interface;
using Aplication.Mappings;
using Aplication.Models.Requests.Product;
using Aplication.Models.Responses;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Aplication.Services
{
    internal class ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork) : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<ProductResponse>> AddAsync(ProductRequest request)
        {
            var product = request.ToEntity();
            await _productRepository.AddAsync(product);
            await _unitOfWork.CommitAsync();
            return Result<ProductResponse>.Success(product.ToResponse());
        }

        public async Task<Result<ProductResponse>> DeleteAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
                return Result<ProductResponse>.Failure("Produto não encontrado");

            _productRepository.Delete(product);
            await _unitOfWork.CommitAsync();
            return Result<ProductResponse>.Success();
        }

        public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync()
        {
            var products =  await _productRepository.GetAllAsync();
            return Result<IEnumerable<ProductResponse>>.Success(products.Select(p => p.ToResponse()));
        }

        public async Task<Result<ProductResponse>> GetByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
                return Result<ProductResponse>.Failure("Produto não encontrado");

            return Result<ProductResponse>.Success(product.ToResponse());
        }

        public async Task<Result<ProductResponse>> UpdateAsync(ProductUpdateRequest request)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);
            if (product is null)
                return Result<ProductResponse>.Failure("Produto não encontrado");

            product.ChangeName(request.Name);
            product.ChangeCategory(request.Category);
            product.ChangeType(request.Type);
            product.ChangePrice(request.Price);
            product.ChangeDescription(request.Description);
            product.ChangeUnit(request.Unit);

            _productRepository.Update(product);
            await _unitOfWork.CommitAsync();
            return Result<ProductResponse>.Success(product.ToResponse());
        }
    }
}
