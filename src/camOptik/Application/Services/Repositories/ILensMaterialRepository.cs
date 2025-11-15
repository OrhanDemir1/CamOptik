using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ILensMaterialRepository : IAsyncRepository<LensMaterial, Guid>, IRepository<LensMaterial, Guid>
{
}