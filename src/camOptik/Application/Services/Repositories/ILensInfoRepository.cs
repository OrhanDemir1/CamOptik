using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ILensInfoRepository : IAsyncRepository<LensInfo, Guid>, IRepository<LensInfo, Guid>
{
}