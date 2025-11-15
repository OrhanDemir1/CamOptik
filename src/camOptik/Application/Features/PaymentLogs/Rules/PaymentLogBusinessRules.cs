using Application.Features.PaymentLogs.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.PaymentLogs.Rules;

public class PaymentLogBusinessRules : BaseBusinessRules
{
    private readonly IPaymentLogRepository _paymentLogRepository;
    private readonly ILocalizationService _localizationService;

    public PaymentLogBusinessRules(IPaymentLogRepository paymentLogRepository, ILocalizationService localizationService)
    {
        _paymentLogRepository = paymentLogRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, PaymentLogsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task PaymentLogShouldExistWhenSelected(PaymentLog? paymentLog)
    {
        if (paymentLog == null)
            await throwBusinessException(PaymentLogsBusinessMessages.PaymentLogNotExists);
    }

    public async Task PaymentLogIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        PaymentLog? paymentLog = await _paymentLogRepository.GetAsync(
            predicate: pl => pl.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await PaymentLogShouldExistWhenSelected(paymentLog);
    }
}