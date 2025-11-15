using Application.Features.CustomerAddresses.Constants;
using Application.Features.CustomerAddresses.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.CustomerAddresses.Constants.CustomerAddressesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.CustomerAddresses.Queries.GetById;

public class GetByIdCustomerAddressQuery : IRequest<GetByIdCustomerAddressResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCustomerAddressQueryHandler : IRequestHandler<GetByIdCustomerAddressQuery, GetByIdCustomerAddressResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICustomerAddressRepository _customerAddressRepository;
        private readonly CustomerAddressBusinessRules _customerAddressBusinessRules;

        public GetByIdCustomerAddressQueryHandler(IMapper mapper, ICustomerAddressRepository customerAddressRepository, CustomerAddressBusinessRules customerAddressBusinessRules)
        {
            _mapper = mapper;
            _customerAddressRepository = customerAddressRepository;
            _customerAddressBusinessRules = customerAddressBusinessRules;
        }

        public async Task<GetByIdCustomerAddressResponse> Handle(GetByIdCustomerAddressQuery request, CancellationToken cancellationToken)
        {
            CustomerAddress? customerAddress = await _customerAddressRepository.GetAsync(
                predicate: ca => ca.Id == request.Id,
                include: ca => ca.Include(ca => ca.Customer),
                cancellationToken: cancellationToken
            );

            await _customerAddressBusinessRules.CustomerAddressShouldExistWhenSelected(customerAddress);

            GetByIdCustomerAddressResponse response = _mapper.Map<GetByIdCustomerAddressResponse>(customerAddress);
            return response;
        }
    }
}