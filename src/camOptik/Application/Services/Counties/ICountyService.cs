using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Counties;

public interface ICountyService
{
    Task<County?> GetAsync(
        Expression<Func<County, bool>> predicate,
        Func<IQueryable<County>, IIncludableQueryable<County, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<County>?> GetListAsync(
        Expression<Func<County, bool>>? predicate = null,
        Func<IQueryable<County>, IOrderedQueryable<County>>? orderBy = null,
        Func<IQueryable<County>, IIncludableQueryable<County, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<County> AddAsync(County county);
    Task<County> UpdateAsync(County county);
    Task<County> DeleteAsync(County county, bool permanent = false);
}
