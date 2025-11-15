using Application.Features.Auth.Constants;
using Application.Features.OperationClaims.Constants;
using Application.Features.UserOperationClaims.Constants;
using Application.Features.Users.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NArchitecture.Core.Security.Constants;
using Application.Features.Products.Constants;
using Application.Features.ProductColors.Constants;
using Application.Features.AgeSegments.Constants;
using Application.Features.Brands.Constants;
using Application.Features.BrandImages.Constants;
using Application.Features.Categories.Constants;
using Application.Features.Colors.Constants;
using Application.Features.Currencies.Constants;
using Application.Features.FrameColors.Constants;
using Application.Features.FrameInfoes.Constants;
using Application.Features.FrameMaterials.Constants;
using Application.Features.FrameShapes.Constants;
using Application.Features.Genders.Constants;
using Application.Features.LensColors.Constants;
using Application.Features.LensInfoes.Constants;
using Application.Features.LensMaterials.Constants;
using Application.Features.Materials.Constants;
using Application.Features.Models.Constants;
using Application.Features.Origins.Constants;
using Application.Features.ProductDegrades.Constants;
using Application.Features.ProductDetails.Constants;
using Application.Features.ProductDetailProperties.Constants;
using Application.Features.ProductImages.Constants;
using Application.Features.ProductUserInfoes.Constants;
using Application.Features.Addresses.Constants;
using Application.Features.Cities.Constants;
using Application.Features.Counties.Constants;
using Application.Features.Customers.Constants;
using Application.Features.CustomerAddresses.Constants;
using Application.Features.Neighbourhoods.Constants;
using Application.Features.Streets.Constants;
using Application.Features.Carts.Constants;
using Application.Features.CartItems.Constants;
using Application.Features.Orders.Constants;
using Application.Features.OrderItems.Constants;
using Application.Features.PaymentLogs.Constants;
using Application.Features.CardBinInfoes.Constants;
using Application.Features.PaymentProviders.Constants;









namespace Persistence.EntityConfigurations;

public class OperationClaimConfiguration : IEntityTypeConfiguration<OperationClaim>
{
    public void Configure(EntityTypeBuilder<OperationClaim> builder)
    {
        builder.ToTable("OperationClaims").HasKey(oc => oc.Id);

        builder.Property(oc => oc.Id).HasColumnName("Id").IsRequired();
        builder.Property(oc => oc.Name).HasColumnName("Name").IsRequired();
        builder.Property(oc => oc.CreatedDate).HasColumnName("CreatedDate").IsRequired();
        builder.Property(oc => oc.UpdatedDate).HasColumnName("UpdatedDate");
        builder.Property(oc => oc.DeletedDate).HasColumnName("DeletedDate");

        builder.HasQueryFilter(oc => !oc.DeletedDate.HasValue);

        builder.HasData(_seeds);

        builder.HasBaseType((string)null!);
    }

    public static int AdminId => 1;
    private IEnumerable<OperationClaim> _seeds
    {
        get
        {
            yield return new() { Id = AdminId, Name = GeneralOperationClaims.Admin };

            IEnumerable<OperationClaim> featureOperationClaims = getFeatureOperationClaims(AdminId);
            foreach (OperationClaim claim in featureOperationClaims)
                yield return claim;
        }
    }

#pragma warning disable S1854 // Unused assignments should be removed
    private IEnumerable<OperationClaim> getFeatureOperationClaims(int initialId)
    {
        int lastId = initialId;
        List<OperationClaim> featureOperationClaims = new();

        #region Auth
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = AuthOperationClaims.Admin },
                new() { Id = ++lastId, Name = AuthOperationClaims.Read },
                new() { Id = ++lastId, Name = AuthOperationClaims.Write },
                new() { Id = ++lastId, Name = AuthOperationClaims.RevokeToken },
            ]
        );
        #endregion

        #region OperationClaims
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Admin },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Read },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Write },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Create },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Update },
                new() { Id = ++lastId, Name = OperationClaimsOperationClaims.Delete },
            ]
        );
        #endregion

        #region UserOperationClaims
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Admin },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Read },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Write },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Create },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Update },
                new() { Id = ++lastId, Name = UserOperationClaimsOperationClaims.Delete },
            ]
        );
        #endregion

        #region Users
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = UsersOperationClaims.Admin },
                new() { Id = ++lastId, Name = UsersOperationClaims.Read },
                new() { Id = ++lastId, Name = UsersOperationClaims.Write },
                new() { Id = ++lastId, Name = UsersOperationClaims.Create },
                new() { Id = ++lastId, Name = UsersOperationClaims.Update },
                new() { Id = ++lastId, Name = UsersOperationClaims.Delete },
            ]
        );
        #endregion

        
        #region Products CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductsOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductsOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductsOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductsOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductsOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductColors CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductColorsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region AgeSegments CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Admin },
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Read },
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Write },
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Create },
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Update },
                new() { Id = ++lastId, Name = AgeSegmentsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Brands CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = BrandsOperationClaims.Admin },
                new() { Id = ++lastId, Name = BrandsOperationClaims.Read },
                new() { Id = ++lastId, Name = BrandsOperationClaims.Write },
                new() { Id = ++lastId, Name = BrandsOperationClaims.Create },
                new() { Id = ++lastId, Name = BrandsOperationClaims.Update },
                new() { Id = ++lastId, Name = BrandsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region BrandImages CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Admin },
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Read },
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Write },
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Create },
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Update },
                new() { Id = ++lastId, Name = BrandImagesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Categories CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Read },
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Write },
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Create },
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Update },
                new() { Id = ++lastId, Name = CategoriesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Colors CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ColorsOperationClaims.Admin },
                new() { Id = ++lastId, Name = ColorsOperationClaims.Read },
                new() { Id = ++lastId, Name = ColorsOperationClaims.Write },
                new() { Id = ++lastId, Name = ColorsOperationClaims.Create },
                new() { Id = ++lastId, Name = ColorsOperationClaims.Update },
                new() { Id = ++lastId, Name = ColorsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Currencies CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Read },
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Write },
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Create },
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Update },
                new() { Id = ++lastId, Name = CurrenciesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region FrameColors CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Admin },
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Read },
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Write },
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Create },
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Update },
                new() { Id = ++lastId, Name = FrameColorsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region FrameInfoes CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Admin },
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Read },
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Write },
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Create },
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Update },
                new() { Id = ++lastId, Name = FrameInfoesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region FrameMaterials CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Admin },
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Read },
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Write },
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Create },
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Update },
                new() { Id = ++lastId, Name = FrameMaterialsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region FrameShapes CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Admin },
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Read },
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Write },
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Create },
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Update },
                new() { Id = ++lastId, Name = FrameShapesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Genders CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = GendersOperationClaims.Admin },
                new() { Id = ++lastId, Name = GendersOperationClaims.Read },
                new() { Id = ++lastId, Name = GendersOperationClaims.Write },
                new() { Id = ++lastId, Name = GendersOperationClaims.Create },
                new() { Id = ++lastId, Name = GendersOperationClaims.Update },
                new() { Id = ++lastId, Name = GendersOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region LensColors CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Admin },
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Read },
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Write },
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Create },
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Update },
                new() { Id = ++lastId, Name = LensColorsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region LensInfoes CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Admin },
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Read },
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Write },
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Create },
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Update },
                new() { Id = ++lastId, Name = LensInfoesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region LensMaterials CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Admin },
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Read },
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Write },
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Create },
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Update },
                new() { Id = ++lastId, Name = LensMaterialsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Materials CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Admin },
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Read },
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Write },
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Create },
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Update },
                new() { Id = ++lastId, Name = MaterialsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Models CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ModelsOperationClaims.Admin },
                new() { Id = ++lastId, Name = ModelsOperationClaims.Read },
                new() { Id = ++lastId, Name = ModelsOperationClaims.Write },
                new() { Id = ++lastId, Name = ModelsOperationClaims.Create },
                new() { Id = ++lastId, Name = ModelsOperationClaims.Update },
                new() { Id = ++lastId, Name = ModelsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Origins CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = OriginsOperationClaims.Admin },
                new() { Id = ++lastId, Name = OriginsOperationClaims.Read },
                new() { Id = ++lastId, Name = OriginsOperationClaims.Write },
                new() { Id = ++lastId, Name = OriginsOperationClaims.Create },
                new() { Id = ++lastId, Name = OriginsOperationClaims.Update },
                new() { Id = ++lastId, Name = OriginsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductDegrades CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductDegradesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductDetails CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductDetailsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductDetailProperties CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductDetailPropertiesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductImages CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductImagesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region ProductUserInfoes CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Admin },
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Read },
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Write },
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Create },
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Update },
                new() { Id = ++lastId, Name = ProductUserInfoesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Addresses CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = AddressesOperationClaims.Admin },
                new() { Id = ++lastId, Name = AddressesOperationClaims.Read },
                new() { Id = ++lastId, Name = AddressesOperationClaims.Write },
                new() { Id = ++lastId, Name = AddressesOperationClaims.Create },
                new() { Id = ++lastId, Name = AddressesOperationClaims.Update },
                new() { Id = ++lastId, Name = AddressesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Cities CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CitiesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CitiesOperationClaims.Read },
                new() { Id = ++lastId, Name = CitiesOperationClaims.Write },
                new() { Id = ++lastId, Name = CitiesOperationClaims.Create },
                new() { Id = ++lastId, Name = CitiesOperationClaims.Update },
                new() { Id = ++lastId, Name = CitiesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Counties CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CountiesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CountiesOperationClaims.Read },
                new() { Id = ++lastId, Name = CountiesOperationClaims.Write },
                new() { Id = ++lastId, Name = CountiesOperationClaims.Create },
                new() { Id = ++lastId, Name = CountiesOperationClaims.Update },
                new() { Id = ++lastId, Name = CountiesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Customers CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CustomersOperationClaims.Admin },
                new() { Id = ++lastId, Name = CustomersOperationClaims.Read },
                new() { Id = ++lastId, Name = CustomersOperationClaims.Write },
                new() { Id = ++lastId, Name = CustomersOperationClaims.Create },
                new() { Id = ++lastId, Name = CustomersOperationClaims.Update },
                new() { Id = ++lastId, Name = CustomersOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region CustomerAddresses CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Read },
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Write },
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Create },
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Update },
                new() { Id = ++lastId, Name = CustomerAddressesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Neighbourhoods CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Admin },
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Read },
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Write },
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Create },
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Update },
                new() { Id = ++lastId, Name = NeighbourhoodsOperationClaims.Delete },
            ]
        );
        #endregion
        
          
        #region Streets CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = StreetsOperationClaims.Admin },
                new() { Id = ++lastId, Name = StreetsOperationClaims.Read },
                new() { Id = ++lastId, Name = StreetsOperationClaims.Write },
                new() { Id = ++lastId, Name = StreetsOperationClaims.Create },
                new() { Id = ++lastId, Name = StreetsOperationClaims.Update },
                new() { Id = ++lastId, Name = StreetsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Carts CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CartsOperationClaims.Admin },
                new() { Id = ++lastId, Name = CartsOperationClaims.Read },
                new() { Id = ++lastId, Name = CartsOperationClaims.Write },
                new() { Id = ++lastId, Name = CartsOperationClaims.Create },
                new() { Id = ++lastId, Name = CartsOperationClaims.Update },
                new() { Id = ++lastId, Name = CartsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region CartItems CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Admin },
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Read },
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Write },
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Create },
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Update },
                new() { Id = ++lastId, Name = CartItemsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region Orders CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = OrdersOperationClaims.Admin },
                new() { Id = ++lastId, Name = OrdersOperationClaims.Read },
                new() { Id = ++lastId, Name = OrdersOperationClaims.Write },
                new() { Id = ++lastId, Name = OrdersOperationClaims.Create },
                new() { Id = ++lastId, Name = OrdersOperationClaims.Update },
                new() { Id = ++lastId, Name = OrdersOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region OrderItems CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Admin },
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Read },
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Write },
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Create },
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Update },
                new() { Id = ++lastId, Name = OrderItemsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region PaymentLogs CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Admin },
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Read },
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Write },
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Create },
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Update },
                new() { Id = ++lastId, Name = PaymentLogsOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region CardBinInfoes CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Admin },
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Read },
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Write },
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Create },
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Update },
                new() { Id = ++lastId, Name = CardBinInfoesOperationClaims.Delete },
            ]
        );
        #endregion
        
        
        #region PaymentProviders CRUD
        featureOperationClaims.AddRange(
            [
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Admin },
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Read },
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Write },
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Create },
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Update },
                new() { Id = ++lastId, Name = PaymentProvidersOperationClaims.Delete },
            ]
        );
        #endregion
        
        return featureOperationClaims;
    }
#pragma warning restore S1854 // Unused assignments should be removed
}
