using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFrameShapeRepository : IAsyncRepository<FrameShape, Guid>, IRepository<FrameShape, Guid>
{
}