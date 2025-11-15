using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.ProductUserInfoes;

public interface IProductUserInfoService
{
    Task<ProductUserInfo?> GetAsync(
        Expression<Func<ProductUserInfo, bool>> predicate,
        Func<IQueryable<ProductUserInfo>, IIncludableQueryable<ProductUserInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<ProductUserInfo>?> GetListAsync(
        Expression<Func<ProductUserInfo, bool>>? predicate = null,
        Func<IQueryable<ProductUserInfo>, IOrderedQueryable<ProductUserInfo>>? orderBy = null,
        Func<IQueryable<ProductUserInfo>, IIncludableQueryable<ProductUserInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<ProductUserInfo> AddAsync(ProductUserInfo productUserInfo);
    Task<ProductUserInfo> UpdateAsync(ProductUserInfo productUserInfo);
    Task<ProductUserInfo> DeleteAsync(ProductUserInfo productUserInfo, bool permanent = false);
}
