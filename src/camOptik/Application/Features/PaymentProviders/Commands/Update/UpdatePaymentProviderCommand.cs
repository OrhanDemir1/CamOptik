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

namespace Application.Features.PaymentProviders.Commands.Update;

public class UpdatePaymentProviderCommand : IRequest<UpdatedPaymentProviderResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Code { get; set; }

    public string[] Roles => [Admin, Write, PaymentProvidersOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentProviders"];

    public class UpdatePaymentProviderCommandHandler : IRequestHandler<UpdatePaymentProviderCommand, UpdatedPaymentProviderResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentProviderRepository _paymentProviderRepository;
        private readonly PaymentProviderBusinessRules _paymentProviderBusinessRules;

        public UpdatePaymentProviderCommandHandler(IMapper mapper, IPaymentProviderRepository paymentProviderRepository,
                                         PaymentProviderBusinessRules paymentProviderBusinessRules)
        {
            _mapper = mapper;
            _paymentProviderRepository = paymentProviderRepository;
            _paymentProviderBusinessRules = paymentProviderBusinessRules;
        }

        public async Task<UpdatedPaymentProviderResponse> Handle(UpdatePaymentProviderCommand request, CancellationToken cancellationToken)
        {
            PaymentProvider? paymentProvider = await _paymentProviderRepository.GetAsync(predicate: pp => pp.Id == request.Id, cancellationToken: cancellationToken);
            await _paymentProviderBusinessRules.PaymentProviderShouldExistWhenSelected(paymentProvider);
            paymentProvider = _mapper.Map(request, paymentProvider);

            await _paymentProviderRepository.UpdateAsync(paymentProvider!);

            UpdatedPaymentProviderResponse response = _mapper.Map<UpdatedPaymentProviderResponse>(paymentProvider);
            return response;
        }
    }
}