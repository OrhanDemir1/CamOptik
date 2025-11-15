using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class LensInfoRepository : EfRepositoryBase<LensInfo, Guid, BaseDbContext>, ILensInfoRepository
{
    public LensInfoRepository(BaseDbContext context) : base(context)
    {
    }
}