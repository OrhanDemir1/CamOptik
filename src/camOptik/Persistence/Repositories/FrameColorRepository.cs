using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FrameColorRepository : EfRepositoryBase<FrameColor, Guid, BaseDbContext>, IFrameColorRepository
{
    public FrameColorRepository(BaseDbContext context) : base(context)
    {
    }
}