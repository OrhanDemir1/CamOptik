using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface ICurrencyRepository : IAsyncRepository<Currency, int>, IRepository<Currency, int>
{
}