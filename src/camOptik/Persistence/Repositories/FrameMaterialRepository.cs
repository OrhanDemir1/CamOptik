using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FrameMaterialRepository : EfRepositoryBase<FrameMaterial, Guid, BaseDbContext>, IFrameMaterialRepository
{
    public FrameMaterialRepository(BaseDbContext context) : base(context)
    {
    }
}