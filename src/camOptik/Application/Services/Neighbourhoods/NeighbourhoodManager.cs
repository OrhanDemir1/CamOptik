using Application.Features.Neighbourhoods.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Neighbourhoods;

public class NeighbourhoodManager : INeighbourhoodService
{
    private readonly INeighbourhoodRepository _neighbourhoodRepository;
    private readonly NeighbourhoodBusinessRules _neighbourhoodBusinessRules;

    public NeighbourhoodManager(INeighbourhoodRepository neighbourhoodRepository, NeighbourhoodBusinessRules neighbourhoodBusinessRules)
    {
        _neighbourhoodRepository = neighbourhoodRepository;
        _neighbourhoodBusinessRules = neighbourhoodBusinessRules;
    }

    public async Task<Neighbourhood?> GetAsync(
        Expression<Func<Neighbourhood, bool>> predicate,
        Func<IQueryable<Neighbourhood>, IIncludableQueryable<Neighbourhood, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Neighbourhood? neighbourhood = await _neighbourhoodRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return neighbourhood;
    }

    public async Task<IPaginate<Neighbourhood>?> GetListAsync(
        Expression<Func<Neighbourhood, bool>>? predicate = null,
        Func<IQueryable<Neighbourhood>, IOrderedQueryable<Neighbourhood>>? orderBy = null,
        Func<IQueryable<Neighbourhood>, IIncludableQueryable<Neighbourhood, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Neighbourhood> neighbourhoodList = await _neighbourhoodRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return neighbourhoodList;
    }

    public async Task<Neighbourhood> AddAsync(Neighbourhood neighbourhood)
    {
        Neighbourhood addedNeighbourhood = await _neighbourhoodRepository.AddAsync(neighbourhood);

        return addedNeighbourhood;
    }

    public async Task<Neighbourhood> UpdateAsync(Neighbourhood neighbourhood)
    {
        Neighbourhood updatedNeighbourhood = await _neighbourhoodRepository.UpdateAsync(neighbourhood);

        return updatedNeighbourhood;
    }

    public async Task<Neighbourhood> DeleteAsync(Neighbourhood neighbourhood, bool permanent = false)
    {
        Neighbourhood deletedNeighbourhood = await _neighbourhoodRepository.DeleteAsync(neighbourhood);

        return deletedNeighbourhood;
    }
}
