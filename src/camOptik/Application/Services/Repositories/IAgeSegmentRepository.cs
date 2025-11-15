using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IAgeSegmentRepository : IAsyncRepository<AgeSegment, Guid>, IRepository<AgeSegment, Guid>
{
}