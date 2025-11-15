using Application.Features.CustomerAddresses.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.CustomerAddresses.Rules;

public class CustomerAddressBusinessRules : BaseBusinessRules
{
    private readonly ICustomerAddressRepository _customerAddressRepository;
    private readonly ILocalizationService _localizationService;

    public CustomerAddressBusinessRules(ICustomerAddressRepository customerAddressRepository, ILocalizationService localizationService)
    {
        _customerAddressRepository = customerAddressRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CustomerAddressesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CustomerAddressShouldExistWhenSelected(CustomerAddress? customerAddress)
    {
        if (customerAddress == null)
            await throwBusinessException(CustomerAddressesBusinessMessages.CustomerAddressNotExists);
    }

    public async Task CustomerAddressIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        CustomerAddress? customerAddress = await _customerAddressRepository.GetAsync(
            predicate: ca => ca.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CustomerAddressShouldExistWhenSelected(customerAddress);
    }
}