using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class NeighbourhoodRepository : EfRepositoryBase<Neighbourhood, Guid, BaseDbContext>, INeighbourhoodRepository
{
    public NeighbourhoodRepository(BaseDbContext context) : base(context)
    {
    }
}