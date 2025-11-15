using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CardBinInfoRepository : EfRepositoryBase<CardBinInfo, Guid, BaseDbContext>, ICardBinInfoRepository
{
    public CardBinInfoRepository(BaseDbContext context) : base(context)
    {
    }
}