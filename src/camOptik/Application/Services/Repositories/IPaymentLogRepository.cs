using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IPaymentLogRepository : IAsyncRepository<PaymentLog, Guid>, IRepository<PaymentLog, Guid>
{
}