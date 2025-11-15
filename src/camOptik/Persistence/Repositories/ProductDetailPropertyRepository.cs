using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class ProductDetailPropertyRepository : EfRepositoryBase<ProductDetailProperty, Guid, BaseDbContext>, IProductDetailPropertyRepository
{
    public ProductDetailPropertyRepository(BaseDbContext context) : base(context)
    {
    }
}