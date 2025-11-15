using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CountyRepository : EfRepositoryBase<County, Guid, BaseDbContext>, ICountyRepository
{
    public CountyRepository(BaseDbContext context) : base(context)
    {
    }
}