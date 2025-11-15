using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class OriginRepository : EfRepositoryBase<Origin, Guid, BaseDbContext>, IOriginRepository
{
    public OriginRepository(BaseDbContext context) : base(context)
    {
    }
}