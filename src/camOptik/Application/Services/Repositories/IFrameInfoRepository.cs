using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFrameInfoRepository : IAsyncRepository<FrameInfo, Guid>, IRepository<FrameInfo, Guid>
{
}