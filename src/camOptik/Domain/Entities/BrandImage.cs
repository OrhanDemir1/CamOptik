using NArchitecture.Core.Persistence.Repositories;

namespace Domain.Entities;
public class BrandImage : Entity<Guid>
{
    public Guid BrandId { get; set; }
    public string ImagePath { get; set; }

    public virtual Brand? Brand { get; set; }

    public BrandImage()
    {
    }

    public BrandImage(Guid brandId, string imagePath) : this()
    {
        BrandId = brandId;
        ImagePath = imagePath;
    }
}
