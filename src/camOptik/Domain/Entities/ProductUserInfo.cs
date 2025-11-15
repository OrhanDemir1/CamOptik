using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class ProductUserInfo : Entity<Guid>
{
    public Guid ProductId { get; set; }
    public string Description { get; set; }
    public string SecurityWarning { get; set; }
    public string InstructionForUse { get; set; }

    public virtual Product? Product { get; set; }

    public ProductUserInfo()
    {
    }

    public ProductUserInfo(Guid productId, string description, string securityWarning, string instructionForUse) : this()
    {
        ProductId = productId;
        Description = description;
        SecurityWarning = securityWarning;
        InstructionForUse = instructionForUse;
    }
}
