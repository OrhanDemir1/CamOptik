using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductColors.Commands.Update;

public class UpdatedProductColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
}