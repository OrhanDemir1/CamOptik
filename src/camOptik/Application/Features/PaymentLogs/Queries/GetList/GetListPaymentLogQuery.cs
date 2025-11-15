using Application.Features.PaymentLogs.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.PaymentLogs.Constants.PaymentLogsOperationClaims;

namespace Application.Features.PaymentLogs.Queries.GetList;

public class GetListPaymentLogQuery : IRequest<GetListResponse<GetListPaymentLogListItemDto>>, ISecuredRequest, ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListPaymentLogs({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetPaymentLogs";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListPaymentLogQueryHandler : IRequestHandler<GetListPaymentLogQuery, GetListResponse<GetListPaymentLogListItemDto>>
    {
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly IMapper _mapper;

        public GetListPaymentLogQueryHandler(IPaymentLogRepository paymentLogRepository, IMapper mapper)
        {
            _paymentLogRepository = paymentLogRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListPaymentLogListItemDto>> Handle(GetListPaymentLogQuery request, CancellationToken cancellationToken)
        {
            IPaginate<PaymentLog> paymentLogs = await _paymentLogRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListPaymentLogListItemDto> response = _mapper.Map<GetListResponse<GetListPaymentLogListItemDto>>(paymentLogs);
            return response;
        }
    }
}