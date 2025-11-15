using Application.Features.PaymentProviders.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.PaymentProviders.Constants.PaymentProvidersOperationClaims;

namespace Application.Features.PaymentProviders.Queries.GetList;

public class GetListPaymentProviderQuery : IRequest<GetListResponse<GetListPaymentProviderListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListPaymentProviders({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetPaymentProviders";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListPaymentProviderQueryHandler : IRequestHandler<GetListPaymentProviderQuery, GetListResponse<GetListPaymentProviderListItemDto>>
    {
        private readonly IPaymentProviderRepository _paymentProviderRepository;
        private readonly IMapper _mapper;

        public GetListPaymentProviderQueryHandler(IPaymentProviderRepository paymentProviderRepository, IMapper mapper)
        {
            _paymentProviderRepository = paymentProviderRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListPaymentProviderListItemDto>> Handle(GetListPaymentProviderQuery request, CancellationToken cancellationToken)
        {
            IPaginate<PaymentProvider> paymentProviders = await _paymentProviderRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListPaymentProviderListItemDto> response = _mapper.Map<GetListResponse<GetListPaymentProviderListItemDto>>(paymentProviders);
            return response;
        }
    }
}