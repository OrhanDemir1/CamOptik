using Application.Features.PaymentProviders.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.PaymentProviders.Rules;

public class PaymentProviderBusinessRules : BaseBusinessRules
{
    private readonly IPaymentProviderRepository _paymentProviderRepository;
    private readonly ILocalizationService _localizationService;

    public PaymentProviderBusinessRules(IPaymentProviderRepository paymentProviderRepository, ILocalizationService localizationService)
    {
        _paymentProviderRepository = paymentProviderRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, PaymentProvidersBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task PaymentProviderShouldExistWhenSelected(PaymentProvider? paymentProvider)
    {
        if (paymentProvider == null)
            await throwBusinessException(PaymentProvidersBusinessMessages.PaymentProviderNotExists);
    }

    public async Task PaymentProviderIdShouldExistWhenSelected(int id, CancellationToken cancellationToken)
    {
        PaymentProvider? paymentProvider = await _paymentProviderRepository.GetAsync(
            predicate: pp => pp.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await PaymentProviderShouldExistWhenSelected(paymentProvider);
    }
}