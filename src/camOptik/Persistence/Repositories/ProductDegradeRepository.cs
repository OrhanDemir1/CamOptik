using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class ProductDegradeRepository : EfRepositoryBase<ProductDegrade, Guid, BaseDbContext>, IProductDegradeRepository
{
    public ProductDegradeRepository(BaseDbContext context) : base(context)
    {
    }
}