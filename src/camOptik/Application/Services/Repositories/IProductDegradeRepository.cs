using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IProductDegradeRepository : IAsyncRepository<ProductDegrade, Guid>, IRepository<ProductDegrade, Guid>
{
}