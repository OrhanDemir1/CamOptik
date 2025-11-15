using Application.Features.Models.Commands.Create;
using Application.Features.Models.Commands.Delete;
using Application.Features.Models.Commands.Update;
using Application.Features.Models.Queries.GetById;
using Application.Features.Models.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Models.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateModelCommand, Model>().ReverseMap();
        CreateMap<Model, CreatedModelResponse>().ReverseMap();

        CreateMap<UpdateModelCommand, Model>().ReverseMap();
        CreateMap<Model, UpdatedModelResponse>().ReverseMap();

        CreateMap<DeleteModelCommand, Model>().ReverseMap();
        CreateMap<Model, DeletedModelResponse>().ReverseMap();

        CreateMap<Model, GetByIdModelResponse>().ReverseMap();

        CreateMap<Model, GetListModelListItemDto>().ReverseMap();
        CreateMap<IPaginate<Model>, GetListResponse<GetListModelListItemDto>>().ReverseMap();
    }
}