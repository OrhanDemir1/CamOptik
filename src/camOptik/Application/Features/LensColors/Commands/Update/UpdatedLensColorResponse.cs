using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensColors.Commands.Update;

public class UpdatedLensColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
}