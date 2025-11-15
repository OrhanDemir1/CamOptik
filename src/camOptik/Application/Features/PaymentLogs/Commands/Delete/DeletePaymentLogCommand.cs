using Application.Features.PaymentLogs.Constants;
using Application.Features.PaymentLogs.Constants;
using Application.Features.PaymentLogs.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.PaymentLogs.Constants.PaymentLogsOperationClaims;

namespace Application.Features.PaymentLogs.Commands.Delete;

public class DeletePaymentLogCommand : IRequest<DeletedPaymentLogResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, PaymentLogsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentLogs"];

    public class DeletePaymentLogCommandHandler : IRequestHandler<DeletePaymentLogCommand, DeletedPaymentLogResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly PaymentLogBusinessRules _paymentLogBusinessRules;

        public DeletePaymentLogCommandHandler(IMapper mapper, IPaymentLogRepository paymentLogRepository,
                                         PaymentLogBusinessRules paymentLogBusinessRules)
        {
            _mapper = mapper;
            _paymentLogRepository = paymentLogRepository;
            _paymentLogBusinessRules = paymentLogBusinessRules;
        }

        public async Task<DeletedPaymentLogResponse> Handle(DeletePaymentLogCommand request, CancellationToken cancellationToken)
        {
            PaymentLog? paymentLog = await _paymentLogRepository.GetAsync(predicate: pl => pl.Id == request.Id, cancellationToken: cancellationToken);
            await _paymentLogBusinessRules.PaymentLogShouldExistWhenSelected(paymentLog);

            await _paymentLogRepository.DeleteAsync(paymentLog!);

            DeletedPaymentLogResponse response = _mapper.Map<DeletedPaymentLogResponse>(paymentLog);
            return response;
        }
    }
}