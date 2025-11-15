using Application.Features.ProductDegrades.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductDegrades;

public class ProductDegradeManager : IProductDegradeService
{
    private readonly IProductDegradeRepository _productDegradeRepository;
    private readonly ProductDegradeBusinessRules _productDegradeBusinessRules;

    public ProductDegradeManager(IProductDegradeRepository productDegradeRepository, ProductDegradeBusinessRules productDegradeBusinessRules)
    {
        _productDegradeRepository = productDegradeRepository;
        _productDegradeBusinessRules = productDegradeBusinessRules;
    }

    public async Task<ProductDegrade?> GetAsync(
        Expression<Func<ProductDegrade, bool>> predicate,
        Func<IQueryable<ProductDegrade>, IIncludableQueryable<ProductDegrade, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        ProductDegrade? productDegrade = await _productDegradeRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return productDegrade;
    }

    public async Task<IPaginate<ProductDegrade>?> GetListAsync(
        Expression<Func<ProductDegrade, bool>>? predicate = null,
        Func<IQueryable<ProductDegrade>, IOrderedQueryable<ProductDegrade>>? orderBy = null,
        Func<IQueryable<ProductDegrade>, IIncludableQueryable<ProductDegrade, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<ProductDegrade> productDegradeList = await _productDegradeRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return productDegradeList;
    }

    public async Task<ProductDegrade> AddAsync(ProductDegrade productDegrade)
    {
        ProductDegrade addedProductDegrade = await _productDegradeRepository.AddAsync(productDegrade);

        return addedProductDegrade;
    }

    public async Task<ProductDegrade> UpdateAsync(ProductDegrade productDegrade)
    {
        ProductDegrade updatedProductDegrade = await _productDegradeRepository.UpdateAsync(productDegrade);

        return updatedProductDegrade;
    }

    public async Task<ProductDegrade> DeleteAsync(ProductDegrade productDegrade, bool permanent = false)
    {
        ProductDegrade deletedProductDegrade = await _productDegradeRepository.DeleteAsync(productDegrade);

        return deletedProductDegrade;
    }
}
