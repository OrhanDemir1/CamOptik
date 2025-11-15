using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class LensColorRepository : EfRepositoryBase<LensColor, Guid, BaseDbContext>, ILensColorRepository
{
    public LensColorRepository(BaseDbContext context) : base(context)
    {
    }
}