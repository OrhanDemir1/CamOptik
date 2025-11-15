using Application.Features.PaymentProviders.Constants;
using Application.Features.PaymentProviders.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.PaymentProviders.Constants.PaymentProvidersOperationClaims;

namespace Application.Features.PaymentProviders.Queries.GetById;

public class GetByIdPaymentProviderQuery : IRequest<GetByIdPaymentProviderResponse>, ISecuredRequest
{
    public int Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdPaymentProviderQueryHandler : IRequestHandler<GetByIdPaymentProviderQuery, GetByIdPaymentProviderResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentProviderRepository _paymentProviderRepository;
        private readonly PaymentProviderBusinessRules _paymentProviderBusinessRules;

        public GetByIdPaymentProviderQueryHandler(IMapper mapper, IPaymentProviderRepository paymentProviderRepository, PaymentProviderBusinessRules paymentProviderBusinessRules)
        {
            _mapper = mapper;
            _paymentProviderRepository = paymentProviderRepository;
            _paymentProviderBusinessRules = paymentProviderBusinessRules;
        }

        public async Task<GetByIdPaymentProviderResponse> Handle(GetByIdPaymentProviderQuery request, CancellationToken cancellationToken)
        {
            PaymentProvider? paymentProvider = await _paymentProviderRepository.GetAsync(predicate: pp => pp.Id == request.Id, cancellationToken: cancellationToken);
            await _paymentProviderBusinessRules.PaymentProviderShouldExistWhenSelected(paymentProvider);

            GetByIdPaymentProviderResponse response = _mapper.Map<GetByIdPaymentProviderResponse>(paymentProvider);
            return response;
        }
    }
}