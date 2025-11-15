using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IPaymentProviderRepository : IAsyncRepository<PaymentProvider, int>, IRepository<PaymentProvider, int>
{
}