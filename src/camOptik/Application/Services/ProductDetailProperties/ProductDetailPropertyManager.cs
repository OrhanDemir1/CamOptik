using Application.Features.ProductDetailProperties.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductDetailProperties;

public class ProductDetailPropertyManager : IProductDetailPropertyService
{
    private readonly IProductDetailPropertyRepository _productDetailPropertyRepository;
    private readonly ProductDetailPropertyBusinessRules _productDetailPropertyBusinessRules;

    public ProductDetailPropertyManager(IProductDetailPropertyRepository productDetailPropertyRepository, ProductDetailPropertyBusinessRules productDetailPropertyBusinessRules)
    {
        _productDetailPropertyRepository = productDetailPropertyRepository;
        _productDetailPropertyBusinessRules = productDetailPropertyBusinessRules;
    }

    public async Task<ProductDetailProperty?> GetAsync(
        Expression<Func<ProductDetailProperty, bool>> predicate,
        Func<IQueryable<ProductDetailProperty>, IIncludableQueryable<ProductDetailProperty, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        ProductDetailProperty? productDetailProperty = await _productDetailPropertyRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return productDetailProperty;
    }

    public async Task<IPaginate<ProductDetailProperty>?> GetListAsync(
        Expression<Func<ProductDetailProperty, bool>>? predicate = null,
        Func<IQueryable<ProductDetailProperty>, IOrderedQueryable<ProductDetailProperty>>? orderBy = null,
        Func<IQueryable<ProductDetailProperty>, IIncludableQueryable<ProductDetailProperty, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<ProductDetailProperty> productDetailPropertyList = await _productDetailPropertyRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return productDetailPropertyList;
    }

    public async Task<ProductDetailProperty> AddAsync(ProductDetailProperty productDetailProperty)
    {
        ProductDetailProperty addedProductDetailProperty = await _productDetailPropertyRepository.AddAsync(productDetailProperty);

        return addedProductDetailProperty;
    }

    public async Task<ProductDetailProperty> UpdateAsync(ProductDetailProperty productDetailProperty)
    {
        ProductDetailProperty updatedProductDetailProperty = await _productDetailPropertyRepository.UpdateAsync(productDetailProperty);

        return updatedProductDetailProperty;
    }

    public async Task<ProductDetailProperty> DeleteAsync(ProductDetailProperty productDetailProperty, bool permanent = false)
    {
        ProductDetailProperty deletedProductDetailProperty = await _productDetailPropertyRepository.DeleteAsync(productDetailProperty);

        return deletedProductDetailProperty;
    }
}
