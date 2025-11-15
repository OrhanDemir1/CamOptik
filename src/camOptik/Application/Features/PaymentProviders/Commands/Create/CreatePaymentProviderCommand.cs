using Application.Features.PaymentProviders.Constants;
using Application.Features.PaymentProviders.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.PaymentProviders.Constants.PaymentProvidersOperationClaims;

namespace Application.Features.PaymentProviders.Commands.Create;

public class CreatePaymentProviderCommand : IRequest<CreatedPaymentProviderResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required string Name { get; set; }
    public required string Code { get; set; }

    public string[] Roles => [Admin, Write, PaymentProvidersOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentProviders"];

    public class CreatePaymentProviderCommandHandler : IRequestHandler<CreatePaymentProviderCommand, CreatedPaymentProviderResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentProviderRepository _paymentProviderRepository;
        private readonly PaymentProviderBusinessRules _paymentProviderBusinessRules;

        public CreatePaymentProviderCommandHandler(IMapper mapper, IPaymentProviderRepository paymentProviderRepository,
                                         PaymentProviderBusinessRules paymentProviderBusinessRules)
        {
            _mapper = mapper;
            _paymentProviderRepository = paymentProviderRepository;
            _paymentProviderBusinessRules = paymentProviderBusinessRules;
        }

        public async Task<CreatedPaymentProviderResponse> Handle(CreatePaymentProviderCommand request, CancellationToken cancellationToken)
        {
            PaymentProvider paymentProvider = _mapper.Map<PaymentProvider>(request);

            await _paymentProviderRepository.AddAsync(paymentProvider);

            CreatedPaymentProviderResponse response = _mapper.Map<CreatedPaymentProviderResponse>(paymentProvider);
            return response;
        }
    }
}