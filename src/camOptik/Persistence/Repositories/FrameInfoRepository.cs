using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FrameInfoRepository : EfRepositoryBase<FrameInfo, Guid, BaseDbContext>, IFrameInfoRepository
{
    public FrameInfoRepository(BaseDbContext context) : base(context)
    {
    }
}