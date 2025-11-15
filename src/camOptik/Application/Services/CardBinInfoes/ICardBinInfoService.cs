using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.CardBinInfoes;

public interface ICardBinInfoService
{
    Task<CardBinInfo?> GetAsync(
        Expression<Func<CardBinInfo, bool>> predicate,
        Func<IQueryable<CardBinInfo>, IIncludableQueryable<CardBinInfo, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<CardBinInfo>?> GetListAsync(
        Expression<Func<CardBinInfo, bool>>? predicate = null,
        Func<IQueryable<CardBinInfo>, IOrderedQueryable<CardBinInfo>>? orderBy = null,
        Func<IQueryable<CardBinInfo>, IIncludableQueryable<CardBinInfo, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<CardBinInfo> AddAsync(CardBinInfo cardBinInfo);
    Task<CardBinInfo> UpdateAsync(CardBinInfo cardBinInfo);
    Task<CardBinInfo> DeleteAsync(CardBinInfo cardBinInfo, bool permanent = false);
}
