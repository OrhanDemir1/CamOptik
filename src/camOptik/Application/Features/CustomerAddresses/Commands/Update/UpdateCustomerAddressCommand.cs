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

namespace Application.Features.CustomerAddresses.Commands.Update;

public class UpdateCustomerAddressCommand : IRequest<UpdatedCustomerAddressResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid CustomerId { get; set; }
    public required Guid AddressId { get; set; }
    public required string Title { get; set; }
    public required bool IsDefault { get; set; }

    public string[] Roles => [Admin, Write, CustomerAddressesOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCustomerAddresses"];

    public class UpdateCustomerAddressCommandHandler : IRequestHandler<UpdateCustomerAddressCommand, UpdatedCustomerAddressResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICustomerAddressRepository _customerAddressRepository;
        private readonly CustomerAddressBusinessRules _customerAddressBusinessRules;

        public UpdateCustomerAddressCommandHandler(IMapper mapper, ICustomerAddressRepository customerAddressRepository,
                                         CustomerAddressBusinessRules customerAddressBusinessRules)
        {
            _mapper = mapper;
            _customerAddressRepository = customerAddressRepository;
            _customerAddressBusinessRules = customerAddressBusinessRules;
        }

        public async Task<UpdatedCustomerAddressResponse> Handle(UpdateCustomerAddressCommand request, CancellationToken cancellationToken)
        {
            CustomerAddress? customerAddress = await _customerAddressRepository.GetAsync(predicate: ca => ca.Id == request.Id, cancellationToken: cancellationToken);
            await _customerAddressBusinessRules.CustomerAddressShouldExistWhenSelected(customerAddress);
            customerAddress = _mapper.Map(request, customerAddress);

            await _customerAddressRepository.UpdateAsync(customerAddress!);

            UpdatedCustomerAddressResponse response = _mapper.Map<UpdatedCustomerAddressResponse>(customerAddress);
            return response;
        }
    }
}