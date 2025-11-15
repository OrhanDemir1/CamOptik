using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CurrencyRepository : EfRepositoryBase<Currency, int, BaseDbContext>, ICurrencyRepository
{
    public CurrencyRepository(BaseDbContext context) : base(context)
    {
    }
}