using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensInfoes;

public interface ILensInfoService
{
    Task<LensInfo?> GetAsync(
        Expression<Func<LensInfo, bool>> predicate,
        Func<IQueryable<LensInfo>, IIncludableQueryable<LensInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<LensInfo>?> GetListAsync(
        Expression<Func<LensInfo, bool>>? predicate = null,
        Func<IQueryable<LensInfo>, IOrderedQueryable<LensInfo>>? orderBy = null,
        Func<IQueryable<LensInfo>, IIncludableQueryable<LensInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<LensInfo> AddAsync(LensInfo lensInfo);
    Task<LensInfo> UpdateAsync(LensInfo lensInfo);
    Task<LensInfo> DeleteAsync(LensInfo lensInfo, bool permanent = false);
}
