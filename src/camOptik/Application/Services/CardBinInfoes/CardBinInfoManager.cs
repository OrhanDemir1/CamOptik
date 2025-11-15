using Application.Features.CardBinInfoes.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.CardBinInfoes;

public class CardBinInfoManager : ICardBinInfoService
{
    private readonly ICardBinInfoRepository _cardBinInfoRepository;
    private readonly CardBinInfoBusinessRules _cardBinInfoBusinessRules;

    public CardBinInfoManager(ICardBinInfoRepository cardBinInfoRepository, CardBinInfoBusinessRules cardBinInfoBusinessRules)
    {
        _cardBinInfoRepository = cardBinInfoRepository;
        _cardBinInfoBusinessRules = cardBinInfoBusinessRules;
    }

    public async Task<CardBinInfo?> GetAsync(
        Expression<Func<CardBinInfo, bool>> predicate,
        Func<IQueryable<CardBinInfo>, IIncludableQueryable<CardBinInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        CardBinInfo? cardBinInfo = await _cardBinInfoRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return cardBinInfo;
    }

    public async Task<IPaginate<CardBinInfo>?> GetListAsync(
        Expression<Func<CardBinInfo, bool>>? predicate = null,
        Func<IQueryable<CardBinInfo>, IOrderedQueryable<CardBinInfo>>? orderBy = null,
        Func<IQueryable<CardBinInfo>, IIncludableQueryable<CardBinInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<CardBinInfo> cardBinInfoList = await _cardBinInfoRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return cardBinInfoList;
    }

    public async Task<CardBinInfo> AddAsync(CardBinInfo cardBinInfo)
    {
        CardBinInfo addedCardBinInfo = await _cardBinInfoRepository.AddAsync(cardBinInfo);

        return addedCardBinInfo;
    }

    public async Task<CardBinInfo> UpdateAsync(CardBinInfo cardBinInfo)
    {
        CardBinInfo updatedCardBinInfo = await _cardBinInfoRepository.UpdateAsync(cardBinInfo);

        return updatedCardBinInfo;
    }

    public async Task<CardBinInfo> DeleteAsync(CardBinInfo cardBinInfo, bool permanent = false)
    {
        CardBinInfo deletedCardBinInfo = await _cardBinInfoRepository.DeleteAsync(cardBinInfo);

        return deletedCardBinInfo;
    }
}
