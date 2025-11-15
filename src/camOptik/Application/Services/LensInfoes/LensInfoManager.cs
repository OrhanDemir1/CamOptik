using Application.Features.LensInfoes.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LensInfoes;

public class LensInfoManager : ILensInfoService
{
    private readonly ILensInfoRepository _lensInfoRepository;
    private readonly LensInfoBusinessRules _lensInfoBusinessRules;

    public LensInfoManager(ILensInfoRepository lensInfoRepository, LensInfoBusinessRules lensInfoBusinessRules)
    {
        _lensInfoRepository = lensInfoRepository;
        _lensInfoBusinessRules = lensInfoBusinessRules;
    }

    public async Task<LensInfo?> GetAsync(
        Expression<Func<LensInfo, bool>> predicate,
        Func<IQueryable<LensInfo>, IIncludableQueryable<LensInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        LensInfo? lensInfo = await _lensInfoRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return lensInfo;
    }

    public async Task<IPaginate<LensInfo>?> GetListAsync(
        Expression<Func<LensInfo, bool>>? predicate = null,
        Func<IQueryable<LensInfo>, IOrderedQueryable<LensInfo>>? orderBy = null,
        Func<IQueryable<LensInfo>, IIncludableQueryable<LensInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<LensInfo> lensInfoList = await _lensInfoRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return lensInfoList;
    }

    public async Task<LensInfo> AddAsync(LensInfo lensInfo)
    {
        LensInfo addedLensInfo = await _lensInfoRepository.AddAsync(lensInfo);

        return addedLensInfo;
    }

    public async Task<LensInfo> UpdateAsync(LensInfo lensInfo)
    {
        LensInfo updatedLensInfo = await _lensInfoRepository.UpdateAsync(lensInfo);

        return updatedLensInfo;
    }

    public async Task<LensInfo> DeleteAsync(LensInfo lensInfo, bool permanent = false)
    {
        LensInfo deletedLensInfo = await _lensInfoRepository.DeleteAsync(lensInfo);

        return deletedLensInfo;
    }
}
