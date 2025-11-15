using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IProductDetailPropertyRepository : IAsyncRepository<ProductDetailProperty, Guid>, IRepository<ProductDetailProperty, Guid>
{
}