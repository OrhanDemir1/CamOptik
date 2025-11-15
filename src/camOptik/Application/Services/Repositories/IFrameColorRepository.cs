using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFrameColorRepository : IAsyncRepository<FrameColor, Guid>, IRepository<FrameColor, Guid>
{
}