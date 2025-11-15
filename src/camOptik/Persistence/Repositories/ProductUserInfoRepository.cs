using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class ProductUserInfoRepository : EfRepositoryBase<ProductUserInfo, Guid, BaseDbContext>, IProductUserInfoRepository
{
    public ProductUserInfoRepository(BaseDbContext context) : base(context)
    {
    }
}