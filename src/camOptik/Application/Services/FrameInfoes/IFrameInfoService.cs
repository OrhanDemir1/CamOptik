using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameInfoes;

public interface IFrameInfoService
{
    Task<FrameInfo?> GetAsync(
        Expression<Func<FrameInfo, bool>> predicate,
        Func<IQueryable<FrameInfo>, IIncludableQueryable<FrameInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FrameInfo>?> GetListAsync(
        Expression<Func<FrameInfo, bool>>? predicate = null,
        Func<IQueryable<FrameInfo>, IOrderedQueryable<FrameInfo>>? orderBy = null,
        Func<IQueryable<FrameInfo>, IIncludableQueryable<FrameInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FrameInfo> AddAsync(FrameInfo frameInfo);
    Task<FrameInfo> UpdateAsync(FrameInfo frameInfo);
    Task<FrameInfo> DeleteAsync(FrameInfo frameInfo, bool permanent = false);
}
