using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IGenderRepository : IAsyncRepository<Gender, int>, IRepository<Gender, int>
{
}