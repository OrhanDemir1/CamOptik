using Application.Features.Origins.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Origins;

public class OriginManager : IOriginService
{
    private readonly IOriginRepository _originRepository;
    private readonly OriginBusinessRules _originBusinessRules;

    public OriginManager(IOriginRepository originRepository, OriginBusinessRules originBusinessRules)
    {
        _originRepository = originRepository;
        _originBusinessRules = originBusinessRules;
    }

    public async Task<Origin?> GetAsync(
        Expression<Func<Origin, bool>> predicate,
        Func<IQueryable<Origin>, IIncludableQueryable<Origin, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Origin? origin = await _originRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return origin;
    }

    public async Task<IPaginate<Origin>?> GetListAsync(
        Expression<Func<Origin, bool>>? predicate = null,
        Func<IQueryable<Origin>, IOrderedQueryable<Origin>>? orderBy = null,
        Func<IQueryable<Origin>, IIncludableQueryable<Origin, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Origin> originList = await _originRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return originList;
    }

    public async Task<Origin> AddAsync(Origin origin)
    {
        Origin addedOrigin = await _originRepository.AddAsync(origin);

        return addedOrigin;
    }

    public async Task<Origin> UpdateAsync(Origin origin)
    {
        Origin updatedOrigin = await _originRepository.UpdateAsync(origin);

        return updatedOrigin;
    }

    public async Task<Origin> DeleteAsync(Origin origin, bool permanent = false)
    {
        Origin deletedOrigin = await _originRepository.DeleteAsync(origin);

        return deletedOrigin;
    }
}
