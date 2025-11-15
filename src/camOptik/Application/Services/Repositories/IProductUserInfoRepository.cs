using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IProductUserInfoRepository : IAsyncRepository<ProductUserInfo, Guid>, IRepository<ProductUserInfo, Guid>
{
}