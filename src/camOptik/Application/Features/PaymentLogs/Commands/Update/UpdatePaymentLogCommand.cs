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
using Domain.Enums;
using static Application.Features.PaymentLogs.Constants.PaymentLogsOperationClaims;

namespace Application.Features.PaymentLogs.Commands.Update;

public class UpdatePaymentLogCommand : IRequest<UpdatedPaymentLogResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required Guid OrderId { get; set; }
    public required int CurrencyId { get; set; }
    public required Guid CardBinInfoId { get; set; }
    public required int PaymentProviderId { get; set; }
    public required string ConversationId { get; set; }
    public string? ProviderTransactionId { get; set; }
    public required string PaymentId { get; set; }
    public required int InstallmentNumber { get; set; }
    public required decimal InstallmentPrice { get; set; }
    public required decimal TotalPrice { get; set; }
    public required decimal PaidPrice { get; set; }
    public required OrderStatus Status { get; set; }
    public required bool IsSuccess { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? RawRequest { get; set; }
    public string? RawResponse { get; set; }

    public string[] Roles => [Admin, Write, PaymentLogsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentLogs"];

    public class UpdatePaymentLogCommandHandler : IRequestHandler<UpdatePaymentLogCommand, UpdatedPaymentLogResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly PaymentLogBusinessRules _paymentLogBusinessRules;

        public UpdatePaymentLogCommandHandler(IMapper mapper, IPaymentLogRepository paymentLogRepository,
                                         PaymentLogBusinessRules paymentLogBusinessRules)
        {
            _mapper = mapper;
            _paymentLogRepository = paymentLogRepository;
            _paymentLogBusinessRules = paymentLogBusinessRules;
        }

        public async Task<UpdatedPaymentLogResponse> Handle(UpdatePaymentLogCommand request, CancellationToken cancellationToken)
        {
            PaymentLog? paymentLog = await _paymentLogRepository.GetAsync(predicate: pl => pl.Id == request.Id, cancellationToken: cancellationToken);
            await _paymentLogBusinessRules.PaymentLogShouldExistWhenSelected(paymentLog);
            paymentLog = _mapper.Map(request, paymentLog);

            await _paymentLogRepository.UpdateAsync(paymentLog!);

            UpdatedPaymentLogResponse response = _mapper.Map<UpdatedPaymentLogResponse>(paymentLog);
            return response;
        }
    }
}