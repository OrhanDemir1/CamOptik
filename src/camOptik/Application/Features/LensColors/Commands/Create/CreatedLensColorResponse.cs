using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensColors.Commands.Create;

public class CreatedLensColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
}