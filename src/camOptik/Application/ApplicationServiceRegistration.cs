using System.Reflection;
using Application.Services.AuthenticatorService;
using Application.Services.AuthService;
using Application.Services.UsersService;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using NArchitecture.Core.Application.Pipelines.Validation;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Abstraction;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Configurations;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Serilog.File;
using NArchitecture.Core.ElasticSearch;
using NArchitecture.Core.ElasticSearch.Models;
using NArchitecture.Core.Localization.Resource.Yaml.DependencyInjection;
using NArchitecture.Core.Mailing;
using NArchitecture.Core.Mailing.MailKit;
using NArchitecture.Core.Security.DependencyInjection;
using NArchitecture.Core.Security.JWT;
using Application.Services.Products;
using Application.Services.ProductColors;
using Application.Services.AgeSegments;
using Application.Services.Brands;
using Application.Services.BrandImages;
using Application.Services.Categories;
using Application.Services.Colors;
using Application.Services.Currencies;
using Application.Services.FrameColors;
using Application.Services.FrameInfoes;
using Application.Services.FrameMaterials;
using Application.Services.FrameShapes;
using Application.Services.Genders;
using Application.Services.LensColors;
using Application.Services.LensInfoes;
using Application.Services.LensMaterials;
using Application.Services.Materials;
using Application.Services.Models;
using Application.Services.Origins;
using Application.Services.ProductDegrades;
using Application.Services.ProductDetails;
using Application.Services.ProductDetailProperties;
using Application.Services.ProductImages;
using Application.Services.ProductUserInfoes;
using Application.Services.Addresses;
using Application.Services.Cities;
using Application.Services.Counties;
using Application.Services.Customers;
using Application.Services.CustomerAddresses;
using Application.Services.Neighbourhoods;
using Application.Services.Streets;
using Application.Services.Carts;
using Application.Services.CartItems;
using Application.Services.Orders;
using Application.Services.OrderItems;
using Application.Services.PaymentLogs;
using Application.Services.CardBinInfoes;
using Application.Services.PaymentProviders;

namespace Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        MailSettings mailSettings,
        FileLogConfiguration fileLogConfiguration,
        ElasticSearchConfig elasticSearchConfig,
        TokenOptions tokenOptions
    )
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            configuration.AddOpenBehavior(typeof(AuthorizationBehavior<,>));
            configuration.AddOpenBehavior(typeof(CachingBehavior<,>));
            configuration.AddOpenBehavior(typeof(CacheRemovingBehavior<,>));
            configuration.AddOpenBehavior(typeof(LoggingBehavior<,>));
            configuration.AddOpenBehavior(typeof(RequestValidationBehavior<,>));
            configuration.AddOpenBehavior(typeof(TransactionScopeBehavior<,>));
        });

        services.AddSubClassesOfType(Assembly.GetExecutingAssembly(), typeof(BaseBusinessRules));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddSingleton<IMailService, MailKitMailService>(_ => new MailKitMailService(mailSettings));
        services.AddSingleton<ILogger, SerilogFileLogger>(_ => new SerilogFileLogger(fileLogConfiguration));
        services.AddSingleton<IElasticSearch, ElasticSearchManager>(_ => new ElasticSearchManager(elasticSearchConfig));

        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<IAuthenticatorService, AuthenticatorManager>();
        services.AddScoped<IUserService, UserManager>();

        services.AddYamlResourceLocalization();

        services.AddSecurityServices<Guid, int, Guid>(tokenOptions);

        services.AddScoped<IProductService, ProductManager>();
        services.AddScoped<IProductColorService, ProductColorManager>();
        services.AddScoped<IAgeSegmentService, AgeSegmentManager>();
        services.AddScoped<IBrandService, BrandManager>();
        services.AddScoped<IBrandImageService, BrandImageManager>();
        services.AddScoped<ICategoryService, CategoryManager>();
        services.AddScoped<IColorService, ColorManager>();
        services.AddScoped<ICurrencyService, CurrencyManager>();
        services.AddScoped<IFrameColorService, FrameColorManager>();
        services.AddScoped<IFrameInfoService, FrameInfoManager>();
        services.AddScoped<IFrameMaterialService, FrameMaterialManager>();
        services.AddScoped<IFrameShapeService, FrameShapeManager>();
        services.AddScoped<IGenderService, GenderManager>();
        services.AddScoped<ILensColorService, LensColorManager>();
        services.AddScoped<ILensInfoService, LensInfoManager>();
        services.AddScoped<ILensMaterialService, LensMaterialManager>();
        services.AddScoped<IMaterialService, MaterialManager>();
        services.AddScoped<IModelService, ModelManager>();
        services.AddScoped<IOriginService, OriginManager>();
        services.AddScoped<IProductDegradeService, ProductDegradeManager>();
        services.AddScoped<IProductDetailService, ProductDetailManager>();
        services.AddScoped<IProductDetailPropertyService, ProductDetailPropertyManager>();
        services.AddScoped<IProductImageService, ProductImageManager>();
        services.AddScoped<IProductUserInfoService, ProductUserInfoManager>();
        services.AddScoped<IAddressService, AddressManager>();
        services.AddScoped<ICityService, CityManager>();
        services.AddScoped<ICountyService, CountyManager>();
        services.AddScoped<ICustomerService, CustomerManager>();
        services.AddScoped<ICustomerAddressService, CustomerAddressManager>();
        services.AddScoped<INeighbourhoodService, NeighbourhoodManager>();
        services.AddScoped<IStreetService, StreetManager>();
        services.AddScoped<ICartService, CartManager>();
        services.AddScoped<ICartItemService, CartItemManager>();
        services.AddScoped<IOrderService, OrderManager>();
        services.AddScoped<IOrderItemService, OrderItemManager>();
        services.AddScoped<IPaymentLogService, PaymentLogManager>();
        services.AddScoped<ICardBinInfoService, CardBinInfoManager>();
        services.AddScoped<IPaymentProviderService, PaymentProviderManager>();
        return services;
    }

    public static IServiceCollection AddSubClassesOfType(
        this IServiceCollection services,
        Assembly assembly,
        Type type,
        Func<IServiceCollection, Type, IServiceCollection>? addWithLifeCycle = null
    )
    {
        var types = assembly.GetTypes().Where(t => t.IsSubclassOf(type) && type != t).ToList();
        foreach (Type? item in types)
            if (addWithLifeCycle == null)
                services.AddScoped(item);
            else
                addWithLifeCycle(services, type);
        return services;
    }
}
