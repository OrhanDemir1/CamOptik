using NArchitecture.Core.Application.Responses;

namespace Application.Features.LensColors.Commands.Delete;

public class DeletedLensColorResponse : IResponse
{
    public Guid Id { get; set; }
}