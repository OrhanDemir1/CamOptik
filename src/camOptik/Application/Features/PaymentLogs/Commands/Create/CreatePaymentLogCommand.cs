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

namespace Application.Features.PaymentLogs.Commands.Create;

public class CreatePaymentLogCommand : IRequest<CreatedPaymentLogResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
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

    public string[] Roles => [Admin, Write, PaymentLogsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetPaymentLogs"];

    public class CreatePaymentLogCommandHandler : IRequestHandler<CreatePaymentLogCommand, CreatedPaymentLogResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly PaymentLogBusinessRules _paymentLogBusinessRules;

        public CreatePaymentLogCommandHandler(IMapper mapper, IPaymentLogRepository paymentLogRepository,
                                         PaymentLogBusinessRules paymentLogBusinessRules)
        {
            _mapper = mapper;
            _paymentLogRepository = paymentLogRepository;
            _paymentLogBusinessRules = paymentLogBusinessRules;
        }

        public async Task<CreatedPaymentLogResponse> Handle(CreatePaymentLogCommand request, CancellationToken cancellationToken)
        {
            PaymentLog paymentLog = _mapper.Map<PaymentLog>(request);

            await _paymentLogRepository.AddAsync(paymentLog);

            CreatedPaymentLogResponse response = _mapper.Map<CreatedPaymentLogResponse>(paymentLog);
            return response;
        }
    }
}