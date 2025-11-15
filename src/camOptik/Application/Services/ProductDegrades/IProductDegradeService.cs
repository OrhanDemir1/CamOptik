using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductDegrades;

public interface IProductDegradeService
{
    Task<ProductDegrade?> GetAsync(
        Expression<Func<ProductDegrade, bool>> predicate,
        Func<IQueryable<ProductDegrade>, IIncludableQueryable<ProductDegrade, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<ProductDegrade>?> GetListAsync(
        Expression<Func<ProductDegrade, bool>>? predicate = null,
        Func<IQueryable<ProductDegrade>, IOrderedQueryable<ProductDegrade>>? orderBy = null,
        Func<IQueryable<ProductDegrade>, IIncludableQueryable<ProductDegrade, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<ProductDegrade> AddAsync(ProductDegrade productDegrade);
    Task<ProductDegrade> UpdateAsync(ProductDegrade productDegrade);
    Task<ProductDegrade> DeleteAsync(ProductDegrade productDegrade, bool permanent = false);
}
