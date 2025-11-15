using NArchitecture.Core.Application.Dtos;

namespace Application.Features.ProductUserInfoes.Queries.GetList;

public class GetListProductUserInfoListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string Description { get; set; }
    public string SecurityWarning { get; set; }
    public string InstructionForUse { get; set; }
}