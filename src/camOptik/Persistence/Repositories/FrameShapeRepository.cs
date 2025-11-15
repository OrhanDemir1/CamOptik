using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FrameShapeRepository : EfRepositoryBase<FrameShape, Guid, BaseDbContext>, IFrameShapeRepository
{
    public FrameShapeRepository(BaseDbContext context) : base(context)
    {
    }
}