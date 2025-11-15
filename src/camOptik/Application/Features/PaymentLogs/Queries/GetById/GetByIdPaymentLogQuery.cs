using Application.Features.PaymentLogs.Constants;
using Application.Features.PaymentLogs.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.PaymentLogs.Constants.PaymentLogsOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.PaymentLogs.Queries.GetById;

public class GetByIdPaymentLogQuery : IRequest<GetByIdPaymentLogResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdPaymentLogQueryHandler : IRequestHandler<GetByIdPaymentLogQuery, GetByIdPaymentLogResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentLogRepository _paymentLogRepository;
        private readonly PaymentLogBusinessRules _paymentLogBusinessRules;

        public GetByIdPaymentLogQueryHandler(IMapper mapper, IPaymentLogRepository paymentLogRepository, PaymentLogBusinessRules paymentLogBusinessRules)
        {
            _mapper = mapper;
            _paymentLogRepository = paymentLogRepository;
            _paymentLogBusinessRules = paymentLogBusinessRules;
        }

        public async Task<GetByIdPaymentLogResponse> Handle(GetByIdPaymentLogQuery request, CancellationToken cancellationToken)
        {
            PaymentLog? paymentLog = await _paymentLogRepository.GetAsync(
                predicate: pl => pl.Id == request.Id,
                include: pl => pl.Include(pl => pl.Order).ThenInclude(o => o.CustomerAddress).ThenInclude(ca => ca.Customer).Include(pl => pl.Currency).Include(pl => pl.CardBinInfo).Include(pl => pl.PaymentProvider),
                cancellationToken: cancellationToken
            );

            await _paymentLogBusinessRules.PaymentLogShouldExistWhenSelected(paymentLog);

            GetByIdPaymentLogResponse response = _mapper.Map<GetByIdPaymentLogResponse>(paymentLog);
            return response;
        }
    }
}