using NArchitecture.Core.Application.Responses;

namespace Application.Features.ProductUserInfoes.Commands.Create;

public class CreatedProductUserInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Description { get; set; }
    public string SecurityWarning { get; set; }
    public string InstructionForUse { get; set; }
}