using Application.Features.FrameInfoes.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FrameInfoes;

public class FrameInfoManager : IFrameInfoService
{
    private readonly IFrameInfoRepository _frameInfoRepository;
    private readonly FrameInfoBusinessRules _frameInfoBusinessRules;

    public FrameInfoManager(IFrameInfoRepository frameInfoRepository, FrameInfoBusinessRules frameInfoBusinessRules)
    {
        _frameInfoRepository = frameInfoRepository;
        _frameInfoBusinessRules = frameInfoBusinessRules;
    }

    public async Task<FrameInfo?> GetAsync(
        Expression<Func<FrameInfo, bool>> predicate,
        Func<IQueryable<FrameInfo>, IIncludableQueryable<FrameInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FrameInfo? frameInfo = await _frameInfoRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return frameInfo;
    }

    public async Task<IPaginate<FrameInfo>?> GetListAsync(
        Expression<Func<FrameInfo, bool>>? predicate = null,
        Func<IQueryable<FrameInfo>, IOrderedQueryable<FrameInfo>>? orderBy = null,
        Func<IQueryable<FrameInfo>, IIncludableQueryable<FrameInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FrameInfo> frameInfoList = await _frameInfoRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return frameInfoList;
    }

    public async Task<FrameInfo> AddAsync(FrameInfo frameInfo)
    {
        FrameInfo addedFrameInfo = await _frameInfoRepository.AddAsync(frameInfo);

        return addedFrameInfo;
    }

    public async Task<FrameInfo> UpdateAsync(FrameInfo frameInfo)
    {
        FrameInfo updatedFrameInfo = await _frameInfoRepository.UpdateAsync(frameInfo);

        return updatedFrameInfo;
    }

    public async Task<FrameInfo> DeleteAsync(FrameInfo frameInfo, bool permanent = false)
    {
        FrameInfo deletedFrameInfo = await _frameInfoRepository.DeleteAsync(frameInfo);

        return deletedFrameInfo;
    }
}
