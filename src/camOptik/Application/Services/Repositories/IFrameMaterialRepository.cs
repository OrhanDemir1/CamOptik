using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFrameMaterialRepository : IAsyncRepository<FrameMaterial, Guid>, IRepository<FrameMaterial, Guid>
{
}