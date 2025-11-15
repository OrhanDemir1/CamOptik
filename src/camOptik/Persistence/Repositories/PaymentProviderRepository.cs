using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class PaymentProviderRepository : EfRepositoryBase<PaymentProvider, int, BaseDbContext>, IPaymentProviderRepository
{
    public PaymentProviderRepository(BaseDbContext context) : base(context)
    {
    }
}