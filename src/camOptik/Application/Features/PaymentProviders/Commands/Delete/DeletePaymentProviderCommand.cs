using Application.Features.PaymentProviders.Constants;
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

namespace Application.Features.PaymentProviders.Commands.Delete;

public class DeletePaymentProviderCommand : IRequest<DeletedPaymentProviderResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public int Id { get; set; }

    public string[] Roles => [Admin, Write, PaymentProvidersOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentProviders"];

    public class DeletePaymentProviderCommandHandler : IRequestHandler<DeletePaymentProviderCommand, DeletedPaymentProviderResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentProviderRepository _paymentProviderRepository;
        private readonly PaymentProviderBusinessRules _paymentProviderBusinessRules;

        public DeletePaymentProviderCommandHandler(IMapper mapper, IPaymentProviderRepository paymentProviderRepository,
                                         PaymentProviderBusinessRules paymentProviderBusinessRules)
        {
            _mapper = mapper;
            _paymentProviderRepository = paymentProviderRepository;
            _paymentProviderBusinessRules = paymentProviderBusinessRules;
        }

        public async Task<DeletedPaymentProviderResponse> Handle(DeletePaymentProviderCommand request, CancellationToken cancellationToken)
        {
            PaymentProvider? paymentProvider = await _paymentProviderRepository.GetAsync(predicate: pp => pp.Id == request.Id, cancellationToken: cancellationToken);
            await _paymentProviderBusinessRules.PaymentProviderShouldExistWhenSelected(paymentProvider);

            await _paymentProviderRepository.DeleteAsync(paymentProvider!);

            DeletedPaymentProviderResponse response = _mapper.Map<DeletedPaymentProviderResponse>(paymentProvider);
            return response;
        }
    }
}