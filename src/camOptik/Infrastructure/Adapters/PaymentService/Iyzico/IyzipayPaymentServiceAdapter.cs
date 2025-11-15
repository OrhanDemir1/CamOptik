using Application.Features.Payments.Commands;
using Application.Features.Payments.Queries.GetListInstallmentByCard;
using Application.Services.PaymentService;
using Domain.Entities;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Globalization;

namespace Infrastructure.Adapters.PaymentService.Iyzico;
public class IyzicoPaymentServiceAdapter : IPaymentService
{
    private readonly Options? _options;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IyzicoPaymentServiceAdapter(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _options = configuration.GetSection("IyzipayOptions").Get<Options>();
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<GetListInstallmentByCardResponse>> GetInstallments(string binNumber, decimal price)
    {

        RetrieveInstallmentInfoRequest request = new RetrieveInstallmentInfoRequest
        {
            BinNumber = binNumber,
            Price = price.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
            Locale = Locale.TR.ToString(),
            ConversationId = Guid.NewGuid().ToString()
        };

        InstallmentInfo installmentInfo = await InstallmentInfo.Retrieve(request, _options);

        GetListInstallmentByCardResponse response = new GetListInstallmentByCardResponse();
        response.Status = installmentInfo.Status; // TODO: buraya bi validaiton falan yazmamız laızm.
                                                  // bussiness rule falan failure geliyor response olarak yanlış girildiğinde onun için gerek.

        if (installmentInfo.Status.ToLower() == "success")
        {
           return GetİnstallmentInformation(response, installmentInfo);
        }

        var list = new List<GetListInstallmentByCardResponse>();
        list.Add(response);
        return list;
    }

    public async Task<CreatedPaymentResponse> Pay(Customer customer, CustomerAddress customerBillingAddress, CustomerAddress customerShippingAddress, List<CartItem> cartItems, Cart cart, CreatePaymentCommand createPaymentCommand)
    {

        CreatePaymentRequest request = new CreatePaymentRequest();
        request.Locale = Locale.TR.ToString();
        request.ConversationId = Guid.NewGuid().ToString(); // ödemenin takip edilecek ID'si
        request.Price = "1"; // toplam tutar
        request.PaidPrice = "1.2"; // komisyonlu toplam tutar
        request.Currency = Iyzipay.Model.Currency.TRY.ToString();
        request.Installment = 1; // taksit sayısı
        request.BasketId = "B67832"; // ödemenin fatura numarası
        request.PaymentChannel = PaymentChannel.WEB.ToString();
        request.PaymentGroup = PaymentGroup.PRODUCT.ToString();
        request.CallbackUrl = "http://localhost:60805/api/Payments/PayCallBack";

        PaymentCard paymentCard = new PaymentCard();
        paymentCard.CardHolderName = "John Doe";
        paymentCard.CardNumber = "5528790000000008";
        paymentCard.ExpireMonth = "12";
        paymentCard.ExpireYear = "2030";
        paymentCard.Cvc = "123";
        paymentCard.RegisterCard = 0;
        request.PaymentCard = paymentCard;

        Buyer buyer = new Buyer();
        buyer.Id = "BY789";
        buyer.Name = "John";
        buyer.Surname = "Doe";
        buyer.GsmNumber = "+905350000000";
        buyer.Email = "email@email.com";
        buyer.IdentityNumber = "74300864791";
        buyer.LastLoginDate = "2015-10-05 12:43:35";
        buyer.RegistrationDate = "2013-04-21 15:12:09";
        buyer.RegistrationAddress = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
        buyer.Ip = "85.34.78.112";
        buyer.City = "Istanbul";
        buyer.Country = "Turkey";
        buyer.ZipCode = "34732";
        request.Buyer = buyer;

        Iyzipay.Model.Address shippingAddress = new Iyzipay.Model.Address();
        shippingAddress.ContactName = "Jane Doe";
        shippingAddress.City = "Istanbul";
        shippingAddress.Country = "Turkey";
        shippingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
        shippingAddress.ZipCode = "34742";
        request.ShippingAddress = shippingAddress;

        Iyzipay.Model.Address billingAddress = new Iyzipay.Model.Address();
        billingAddress.ContactName = "Jane Doe";
        billingAddress.City = "Istanbul";
        billingAddress.Country = "Turkey";
        billingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
        billingAddress.ZipCode = "34742";
        request.BillingAddress = billingAddress;

        List<BasketItem> basketItems = new List<BasketItem>();
        BasketItem firstBasketItem = new BasketItem();
        firstBasketItem.Id = "BI101";
        firstBasketItem.Name = "Binocular";
        firstBasketItem.Category1 = "Collectibles";
        firstBasketItem.Category2 = "Accessories";
        firstBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
        firstBasketItem.Price = "0.3";
        basketItems.Add(firstBasketItem);

        BasketItem secondBasketItem = new BasketItem();
        secondBasketItem.Id = "BI102";
        secondBasketItem.Name = "Game code";
        secondBasketItem.Category1 = "Game";
        secondBasketItem.Category2 = "Online Game Items";
        secondBasketItem.ItemType = BasketItemType.VIRTUAL.ToString();
        secondBasketItem.Price = "0.5";
        basketItems.Add(secondBasketItem);

        BasketItem thirdBasketItem = new BasketItem();
        thirdBasketItem.Id = "BI103";
        thirdBasketItem.Name = "Usb";
        thirdBasketItem.Category1 = "Electronics";
        thirdBasketItem.Category2 = "Usb / Cable";
        thirdBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
        thirdBasketItem.Price = "0.2";
        basketItems.Add(thirdBasketItem);
        request.BasketItems = basketItems;

        ThreedsInitialize threedsInitialize = await ThreedsInitialize.Create(request, _options);

        CreatedPaymentResponse response = new CreatedPaymentResponse();
        response.PaymentHTML = threedsInitialize.HtmlContent;
        return response;
    }


    private static List<GetListInstallmentByCardResponse> GetİnstallmentInformation(GetListInstallmentByCardResponse response, InstallmentInfo installmentInfo)
    {
        List<GetListInstallmentByCardResponse> responses = new List<GetListInstallmentByCardResponse>();
        foreach (var installmentDetail in installmentInfo.InstallmentDetails)
        {
            List<GetInstallmentOption> list = new List<GetInstallmentOption>();
            foreach (var item in installmentDetail.InstallmentPrices)
            {
                GetInstallmentOption option = new GetInstallmentOption();
                option.InstallmentNumber = item.InstallmentNumber;
                option.InstallmentPrice = item.Price;
                option.TotalPrice = item.TotalPrice;
                list.Add(option);
            }

            response.BankName = installmentDetail.BankName;
            response.CardFamilyName = installmentDetail.CardFamilyName;
            response.Options = list;

            responses.Add(response);
        }

        return responses;
    }
}


//        CreatePaymentRequest request = new CreatePaymentRequest();
//        request.Locale = Locale.TR.ToString();
//        request.ConversationId = Guid.NewGuid().ToString();
//request.Price = cart.TotalPrice.ToString("F2", CultureInfo.InvariantCulture);
//        request.PaidPrice = cart.PaidPrice.ToString("F2", CultureInfo.InvariantCulture);
//        request.Currency = Iyzipay.Model.Currency.TRY.ToString();
//        request.Installment = createPaymentCommand.InstallmentNumber;
//        request.BasketId = cart.Id.ToString();
//        request.PaymentChannel = PaymentChannel.WEB.ToString();
//        request.PaymentGroup = PaymentGroup.PRODUCT.ToString();
//        request.CallbackUrl = "http://localhost:60805/api/Payments/PayCallBack";

//        PaymentCard paymentCard = new PaymentCard();
//paymentCard.CardHolderName = createPaymentCommand.CardHolderName;
//        paymentCard.CardNumber = createPaymentCommand.CardNumber;
//        paymentCard.ExpireMonth = createPaymentCommand.ExpireMonth;
//        paymentCard.ExpireYear = createPaymentCommand.ExpireYear;
//        paymentCard.Cvc = createPaymentCommand.Cvc;
//        paymentCard.RegisterCard = createPaymentCommand.RegisterCard;
//        request.PaymentCard = paymentCard;

//        Buyer buyer = new Buyer();
//buyer.Id = customer.Id.ToString();
//        buyer.Name = customer.FirstName;
//        buyer.Surname = customer.LastName;
//        buyer.GsmNumber = customer.PhoneNumber;
//        buyer.Email = customer.User.Email;
//        buyer.IdentityNumber = createPaymentCommand.IdentityNumber;
//        buyer.LastLoginDate = createPaymentCommand.LastLoginDate;
//        buyer.RegistrationDate = customer.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss");
//        buyer.RegistrationAddress = customerBillingAddress.Address.Street.Neighbourhood.Name + " Mah. " + customerBillingAddress.Address.Street.Name + " Sok. " + " No: " + customerBillingAddress.Address.BuildingNumber + "/" + customerBillingAddress.Address.ApartmentNumber;
//        buyer.Ip = ip;
//        buyer.City = customerBillingAddress.Address.Street.Neighbourhood.County.City.Name;
//        buyer.Country = "Turkey";
//        buyer.ZipCode = customerBillingAddress.Address.PostalCode;
//        request.Buyer = buyer;

//        Iyzipay.Model.Address shippingAddress = new Iyzipay.Model.Address();
//shippingAddress.ContactName = customer.FirstName + " " + customer.LastName;
//        shippingAddress.City = customerShippingAddress.Address.Street.Neighbourhood.County.City.Name;
//        shippingAddress.Country = "Turkey";
//        shippingAddress.Description = customerShippingAddress.Address.Street.Neighbourhood.Name + " Mah. " + customerShippingAddress.Address.Street.Name + " Sok. " + " No: " + customerShippingAddress.Address.BuildingNumber + "/" + customerShippingAddress.Address.ApartmentNumber;
//        shippingAddress.ZipCode = customerShippingAddress.Address.PostalCode;
//        request.ShippingAddress = shippingAddress;

//        Iyzipay.Model.Address billingAddress = new Iyzipay.Model.Address();
//billingAddress.ContactName = customer.FirstName + " " + customer.LastName;
//        billingAddress.City = customerBillingAddress.Address.Street.Neighbourhood.County.City.Name;
//        billingAddress.Country = "Turkey";
//        billingAddress.Description = customerBillingAddress.Address.Street.Neighbourhood.Name + " Mah. " + customerBillingAddress.Address.Street.Name + " Sok. " + " No: " + customerBillingAddress.Address.BuildingNumber + "/" + customerBillingAddress.Address.ApartmentNumber;
//        billingAddress.ZipCode = customerBillingAddress.Address.PostalCode;
//        request.BillingAddress = billingAddress;

//        List<BasketItem> basketItems = new List<BasketItem>();
//        foreach (var cartItem in cartItems)
//        {
//            BasketItem basketItem = new BasketItem();
//basketItem.Id = cartItem.Id.ToString();
//            basketItem.Name = cartItem.Product.Name;
//            basketItem.Category1 = cartItem.Product.Category.Name;
//            basketItem.Category2 = cartItem.Product.Category.Name;
//            basketItem.ItemType = BasketItemType.PHYSICAL.ToString();
//            basketItem.Price = cartItem.Product.Price.ToString("F2", CultureInfo.InvariantCulture);
//            basketItems.Add(basketItem);
//        }
//        request.BasketItems = basketItems;