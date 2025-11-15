using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class ProductColorRepository : EfRepositoryBase<ProductColor, Guid, BaseDbContext>, IProductColorRepository
{
    public ProductColorRepository(BaseDbContext context) : base(context)
    {
    }
}