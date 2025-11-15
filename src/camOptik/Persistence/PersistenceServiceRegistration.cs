using Application.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Persistence.DependencyInjection;
using Persistence.Contexts;
using Persistence.Repositories;

namespace Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        //services.AddDbContext<BaseDbContext>(options => options.UseInMemoryDatabase("BaseDb"));
        services.AddDbContext<BaseDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("CamOptikDb")));

        services.AddDbMigrationApplier(buildServices => buildServices.GetRequiredService<BaseDbContext>());

        services.AddScoped<IEmailAuthenticatorRepository, EmailAuthenticatorRepository>();
        services.AddScoped<IOperationClaimRepository, OperationClaimRepository>();
        services.AddScoped<IOtpAuthenticatorRepository, OtpAuthenticatorRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserOperationClaimRepository, UserOperationClaimRepository>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductColorRepository, ProductColorRepository>();
        services.AddScoped<IAgeSegmentRepository, AgeSegmentRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IBrandImageRepository, BrandImageRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IColorRepository, ColorRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IFrameColorRepository, FrameColorRepository>();
        services.AddScoped<IFrameInfoRepository, FrameInfoRepository>();
        services.AddScoped<IFrameMaterialRepository, FrameMaterialRepository>();
        services.AddScoped<IFrameShapeRepository, FrameShapeRepository>();
        services.AddScoped<IGenderRepository, GenderRepository>();
        services.AddScoped<ILensColorRepository, LensColorRepository>();
        services.AddScoped<ILensInfoRepository, LensInfoRepository>();
        services.AddScoped<ILensMaterialRepository, LensMaterialRepository>();
        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<IModelRepository, ModelRepository>();
        services.AddScoped<IOriginRepository, OriginRepository>();
        services.AddScoped<IProductDegradeRepository, ProductDegradeRepository>();
        services.AddScoped<IProductDetailRepository, ProductDetailRepository>();
        services.AddScoped<IProductDetailPropertyRepository, ProductDetailPropertyRepository>();
        services.AddScoped<IProductImageRepository, ProductImageRepository>();
        services.AddScoped<IProductUserInfoRepository, ProductUserInfoRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<ICountyRepository, CountyRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerAddressRepository, CustomerAddressRepository>();
        services.AddScoped<INeighbourhoodRepository, NeighbourhoodRepository>();
        services.AddScoped<IStreetRepository, StreetRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICartItemRepository, CartItemRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IPaymentLogRepository, PaymentLogRepository>();
        services.AddScoped<ICardBinInfoRepository, CardBinInfoRepository>();
        services.AddScoped<IPaymentProviderRepository, PaymentProviderRepository>();
        return services;
    }
}
