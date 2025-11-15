using System.Reflection;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Persistence.Contexts;

public class BaseDbContext : DbContext
{
    protected IConfiguration Configuration { get; set; }
    public DbSet<EmailAuthenticator> EmailAuthenticators { get; set; }
    public DbSet<OperationClaim> OperationClaims { get; set; }
    public DbSet<OtpAuthenticator> OtpAuthenticators { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserOperationClaim> UserOperationClaims { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductColor> ProductColors { get; set; }
    public DbSet<AgeSegment> AgeSegments { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<BrandImage> BrandImages { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<FrameColor> FrameColors { get; set; }
    public DbSet<FrameInfo> FrameInfoes { get; set; }
    public DbSet<FrameMaterial> FrameMaterials { get; set; }
    public DbSet<FrameShape> FrameShapes { get; set; }
    public DbSet<Gender> Genders { get; set; }
    public DbSet<LensColor> LensColors { get; set; }
    public DbSet<LensInfo> LensInfoes { get; set; }
    public DbSet<LensMaterial> LensMaterials { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Model> Models { get; set; }
    public DbSet<Origin> Origins { get; set; }
    public DbSet<ProductDegrade> ProductDegrades { get; set; }
    public DbSet<ProductDetail> ProductDetails { get; set; }
    public DbSet<ProductDetailProperty> ProductDetailProperties { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ProductUserInfo> ProductUserInfoes { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<County> Counties { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerAddress> CustomerAddresses { get; set; }
    public DbSet<Neighbourhood> Neighbourhoods { get; set; }
    public DbSet<Street> Streets { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<PaymentLog> PaymentLogs { get; set; }
    public DbSet<CardBinInfo> CardBinInfoes { get; set; }
    public DbSet<PaymentProvider> PaymentProviders { get; set; }

    public BaseDbContext(DbContextOptions dbContextOptions, IConfiguration configuration)
        : base(dbContextOptions)
    {
        Configuration = configuration;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
