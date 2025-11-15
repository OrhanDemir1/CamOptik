using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICartRepository : IAsyncRepository<Cart, Guid>, IRepository<Cart, Guid>
{
}