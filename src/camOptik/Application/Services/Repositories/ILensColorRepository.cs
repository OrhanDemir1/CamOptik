using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ILensColorRepository : IAsyncRepository<LensColor, Guid>, IRepository<LensColor, Guid>
{
}