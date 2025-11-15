using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface INeighbourhoodRepository : IAsyncRepository<Neighbourhood, Guid>, IRepository<Neighbourhood, Guid>
{
}