using Application.Features.CustomerAddresses.Constants;
using Application.Features.CustomerAddresses.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.CustomerAddresses.Constants.CustomerAddressesOperationClaims;

namespace Application.Features.CustomerAddresses.Commands.Create;

public class CreateCustomerAddressCommand : IRequest<CreatedCustomerAddressResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid CustomerId { get; set; }
    public required Guid AddressId { get; set; }
    public required string Title { get; set; }
    public required bool IsDefault { get; set; }

    public string[] Roles => [Admin, Write, CustomerAddressesOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCustomerAddresses"];

    public class CreateCustomerAddressCommandHandler : IRequestHandler<CreateCustomerAddressCommand, CreatedCustomerAddressResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICustomerAddressRepository _customerAddressRepository;
        private readonly CustomerAddressBusinessRules _customerAddressBusinessRules;

        public CreateCustomerAddressCommandHandler(IMapper mapper, ICustomerAddressRepository customerAddressRepository,
                                         CustomerAddressBusinessRules customerAddressBusinessRules)
        {
            _mapper = mapper;
            _customerAddressRepository = customerAddressRepository;
            _customerAddressBusinessRules = customerAddressBusinessRules;
        }

        public async Task<CreatedCustomerAddressResponse> Handle(CreateCustomerAddressCommand request, CancellationToken cancellationToken)
        {
            CustomerAddress customerAddress = _mapper.Map<CustomerAddress>(request);

            await _customerAddressRepository.AddAsync(customerAddress);

            CreatedCustomerAddressResponse response = _mapper.Map<CreatedCustomerAddressResponse>(customerAddress);
            return response;
        }
    }
}