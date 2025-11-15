using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class PaymentLogRepository : EfRepositoryBase<PaymentLog, Guid, BaseDbContext>, IPaymentLogRepository
{
    public PaymentLogRepository(BaseDbContext context) : base(context)
    {
    }
}