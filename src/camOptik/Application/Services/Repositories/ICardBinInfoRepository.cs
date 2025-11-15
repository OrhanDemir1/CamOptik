using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICardBinInfoRepository : IAsyncRepository<CardBinInfo, Guid>, IRepository<CardBinInfo, Guid>
{
}