using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameColors;

public interface IFrameColorService
{
    Task<FrameColor?> GetAsync(
        Expression<Func<FrameColor, bool>> predicate,
        Func<IQueryable<FrameColor>, IIncludableQueryable<FrameColor, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FrameColor>?> GetListAsync(
        Expression<Func<FrameColor, bool>>? predicate = null,
        Func<IQueryable<FrameColor>, IOrderedQueryable<FrameColor>>? orderBy = null,
        Func<IQueryable<FrameColor>, IIncludableQueryable<FrameColor, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FrameColor> AddAsync(FrameColor frameColor);
    Task<FrameColor> UpdateAsync(FrameColor frameColor);
    Task<FrameColor> DeleteAsync(FrameColor frameColor, bool permanent = false);
}
