using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductDetailProperties;

public interface IProductDetailPropertyService
{
    Task<ProductDetailProperty?> GetAsync(
        Expression<Func<ProductDetailProperty, bool>> predicate,
        Func<IQueryable<ProductDetailProperty>, IIncludableQueryable<ProductDetailProperty, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<ProductDetailProperty>?> GetListAsync(
        Expression<Func<ProductDetailProperty, bool>>? predicate = null,
        Func<IQueryable<ProductDetailProperty>, IOrderedQueryable<ProductDetailProperty>>? orderBy = null,
        Func<IQueryable<ProductDetailProperty>, IIncludableQueryable<ProductDetailProperty, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<ProductDetailProperty> AddAsync(ProductDetailProperty productDetailProperty);
    Task<ProductDetailProperty> UpdateAsync(ProductDetailProperty productDetailProperty);
    Task<ProductDetailProperty> DeleteAsync(ProductDetailProperty productDetailProperty, bool permanent = false);
}
