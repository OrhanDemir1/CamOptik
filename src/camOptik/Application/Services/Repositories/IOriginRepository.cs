using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IOriginRepository : IAsyncRepository<Origin, Guid>, IRepository<Origin, Guid>
{
}