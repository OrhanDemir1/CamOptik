using Application.Features.Products.Queries.GetList;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using static Application.Features.Products.Constants.ProductsOperationClaims;

namespace Application.Features.Products.Queries.GetListByContainsProductName;
public class GetListByContainsProductNameQuery : IRequest<GetListResponse<GetListProductListItemDto>>//, ISecuredRequest
{
    public PageRequest PageRequest { get; set; }
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public string[] Roles => [Admin, Read];
    public TimeSpan? SlidingExpiration { get; }

    public class GetListByContainsProductNameQueryHandler : IRequestHandler<GetListByContainsProductNameQuery, GetListResponse<GetListProductListItemDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public GetListByContainsProductNameQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListProductListItemDto>> Handle(GetListByContainsProductNameQuery request, CancellationToken cancellationToken)
        {
            if (request.Search == null || request.Search == "")
            {
                IPaginate<Product> products = await _productRepository.GetListAsync(
                    index: request.PageRequest.PageIndex,
                    size: request.PageRequest.PageSize,
                    cancellationToken: cancellationToken,
                    include: p => p.Include(p => p.Category).Include(p => p.Brand).Include(p => p.AgeSegment).Include(p => p.Gender).Include(p => p.Currency)
                );

                GetListResponse<GetListProductListItemDto> response = _mapper.Map<GetListResponse<GetListProductListItemDto>>(products);
                return response;
            }
            else if ((request.Search != null || request.Search != "") && request.CategoryId != null)
            {
                IPaginate<Product> products = await _productRepository.GetListAsync(
                    index: request.PageRequest.PageIndex,
                    size: request.PageRequest.PageSize,
                    cancellationToken: cancellationToken,
                    include: p => p.Include(p => p.Category).Include(p => p.Brand).Include(p => p.AgeSegment).Include(p => p.Gender).Include(p => p.Currency),
                    predicate: z => z.Name.ToLower().Contains(request.Search.ToLower()) && z.CategoryId == request.CategoryId);

                GetListResponse<GetListProductListItemDto> response = _mapper.Map<GetListResponse<GetListProductListItemDto>>(products);
                return response;
            }
            else
            {
                IPaginate<Product> products = await _productRepository.GetListAsync(
                    index: request.PageRequest.PageIndex,
                    size: request.PageRequest.PageSize,
                    cancellationToken: cancellationToken,
                    include: p => p.Include(p => p.Category).Include(p => p.Brand).Include(p => p.AgeSegment).Include(p => p.Gender).Include(p => p.Currency),
                    predicate: z => z.Name.ToLower().Contains(request.Search.ToLower()));

                GetListResponse<GetListProductListItemDto> response = _mapper.Map<GetListResponse<GetListProductListItemDto>>(products);
                return response;
            }

        }
    }
}
