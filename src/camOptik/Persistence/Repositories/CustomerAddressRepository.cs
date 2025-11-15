using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class CustomerAddressRepository : EfRepositoryBase<CustomerAddress, Guid, BaseDbContext>, ICustomerAddressRepository
{
    public CustomerAddressRepository(BaseDbContext context) : base(context)
    {
    }
}