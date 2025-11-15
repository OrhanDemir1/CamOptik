using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IProductColorRepository : IAsyncRepository<ProductColor, Guid>, IRepository<ProductColor, Guid>
{
}