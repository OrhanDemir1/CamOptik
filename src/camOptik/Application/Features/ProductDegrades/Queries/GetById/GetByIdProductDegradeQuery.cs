using Application.Features.ProductDegrades.Constants;
using Application.Features.ProductDegrades.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.ProductDegrades.Constants.ProductDegradesOperationClaims;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ProductDegrades.Queries.GetById;

public class GetByIdProductDegradeQuery : IRequest<GetByIdProductDegradeResponse>, ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdProductDegradeQueryHandler : IRequestHandler<GetByIdProductDegradeQuery, GetByIdProductDegradeResponse>
    {
        private readonly IMapper _mapper;
        private readonly IProductDegradeRepository _productDegradeRepository;
        private readonly ProductDegradeBusinessRules _productDegradeBusinessRules;

        public GetByIdProductDegradeQueryHandler(IMapper mapper, IProductDegradeRepository productDegradeRepository, ProductDegradeBusinessRules productDegradeBusinessRules)
        {
            _mapper = mapper;
            _productDegradeRepository = productDegradeRepository;
            _productDegradeBusinessRules = productDegradeBusinessRules;
        }

        public async Task<GetByIdProductDegradeResponse> Handle(GetByIdProductDegradeQuery request, CancellationToken cancellationToken)
        {
            ProductDegrade? productDegrade = await _productDegradeRepository.GetAsync(
                predicate: pd => pd.Id == request.Id,
                include: pd => pd.Include(pd => pd.ProductDetail).ThenInclude(pd => pd.Product),
                cancellationToken: cancellationToken
            );

            await _productDegradeBusinessRules.ProductDegradeShouldExistWhenSelected(productDegrade);

            GetByIdProductDegradeResponse response = _mapper.Map<GetByIdProductDegradeResponse>(productDegrade);
            return response;
        }
    }
}