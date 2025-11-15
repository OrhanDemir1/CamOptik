using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class LensMaterialRepository : EfRepositoryBase<LensMaterial, Guid, BaseDbContext>, ILensMaterialRepository
{
    public LensMaterialRepository(BaseDbContext context) : base(context)
    {
    }
}