using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class BrandImageRepository : EfRepositoryBase<BrandImage, Guid, BaseDbContext>, IBrandImageRepository
{
    public BrandImageRepository(BaseDbContext context) : base(context)
    {
    }
}