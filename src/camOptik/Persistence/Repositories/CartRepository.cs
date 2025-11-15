using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CartRepository : EfRepositoryBase<Cart, Guid, BaseDbContext>, ICartRepository
{
    public CartRepository(BaseDbContext context) : base(context)
    {
    }
}