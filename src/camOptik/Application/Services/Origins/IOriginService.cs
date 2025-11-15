using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Origins;

public interface IOriginService
{
    Task<Origin?> GetAsync(
        Expression<Func<Origin, bool>> predicate,
        Func<IQueryable<Origin>, IIncludableQueryable<Origin, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Origin>?> GetListAsync(
        Expression<Func<Origin, bool>>? predicate = null,
        Func<IQueryable<Origin>, IOrderedQueryable<Origin>>? orderBy = null,
        Func<IQueryable<Origin>, IIncludableQueryable<Origin, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Origin> AddAsync(Origin origin);
    Task<Origin> UpdateAsync(Origin origin);
    Task<Origin> DeleteAsync(Origin origin, bool permanent = false);
}
