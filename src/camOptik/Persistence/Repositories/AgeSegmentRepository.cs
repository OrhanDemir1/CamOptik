using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class AgeSegmentRepository : EfRepositoryBase<AgeSegment, Guid, BaseDbContext>, IAgeSegmentRepository
{
    public AgeSegmentRepository(BaseDbContext context) : base(context)
    {
    }
}