using Application.Features.Counties.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Counties;

public class CountyManager : ICountyService
{
    private readonly ICountyRepository _countyRepository;
    private readonly CountyBusinessRules _countyBusinessRules;

    public CountyManager(ICountyRepository countyRepository, CountyBusinessRules countyBusinessRules)
    {
        _countyRepository = countyRepository;
        _countyBusinessRules = countyBusinessRules;
    }

    public async Task<County?> GetAsync(
        Expression<Func<County, bool>> predicate,
        Func<IQueryable<County>, IIncludableQueryable<County, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        County? county = await _countyRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return county;
    }

    public async Task<IPaginate<County>?> GetListAsync(
        Expression<Func<County, bool>>? predicate = null,
        Func<IQueryable<County>, IOrderedQueryable<County>>? orderBy = null,
        Func<IQueryable<County>, IIncludableQueryable<County, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<County> countyList = await _countyRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return countyList;
    }

    public async Task<County> AddAsync(County county)
    {
        County addedCounty = await _countyRepository.AddAsync(county);

        return addedCounty;
    }

    public async Task<County> UpdateAsync(County county)
    {
        County updatedCounty = await _countyRepository.UpdateAsync(county);

        return updatedCounty;
    }

    public async Task<County> DeleteAsync(County county, bool permanent = false)
    {
        County deletedCounty = await _countyRepository.DeleteAsync(county);

        return deletedCounty;
    }
}
