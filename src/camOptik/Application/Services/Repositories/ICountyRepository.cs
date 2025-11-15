using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICountyRepository : IAsyncRepository<County, Guid>, IRepository<County, Guid>
{
}