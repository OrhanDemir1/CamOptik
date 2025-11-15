using Application.Features.ProductUserInfoes.Constants;
using Application.Features.ProductUserInfoes.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.ProductUserInfoes.Constants.ProductUserInfoesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ProductUserInfoes.Queries.GetById;

public class GetByIdProductUserInfoQuery : IRequest<GetByIdProductUserInfoResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdProductUserInfoQueryHandler : IRequestHandler<GetByIdProductUserInfoQuery, GetByIdProductUserInfoResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductUserInfoRepository _productUserInfoRepository;
        private readonly ProductUserInfoBusinessRules _productUserInfoBusinessRules;

        public GetByIdProductUserInfoQueryHandler(IMapper mapper, IProductUserInfoRepository productUserInfoRepository, ProductUserInfoBusinessRules productUserInfoBusinessRules)
        {
            _mapper = mapper;
            _productUserInfoRepository = productUserInfoRepository;
            _productUserInfoBusinessRules = productUserInfoBusinessRules;
        }

        public async Task<GetByIdProductUserInfoResponse> Handle(GetByIdProductUserInfoQuery request, CancellationToken cancellationToken)
        {
            ProductUserInfo? productUserInfo = await _productUserInfoRepository.GetAsync(
                predicate: pui => pui.Id == request.Id,
                include: pui => pui.Include(pui => pui.Product),
                cancellationToken: cancellationToken
            );

            await _productUserInfoBusinessRules.ProductUserInfoShouldExistWhenSelected(productUserInfo);

            GetByIdProductUserInfoResponse response = _mapper.Map<GetByIdProductUserInfoResponse>(productUserInfo);
            return response;
        }
    }
}