using Application.Features.Payments.Commands;
using Application.Features.Payments.Queries.GetListInstallmentByCard;
using Domain.Entities;

namespace Application.Services.PaymentService;
public interface IPaymentService
{
    Task<CreatedPaymentResponse> Pay(Customer customer, CustomerAddress customerBillingAddress, CustomerAddress customerShippingAddress,
                     List<CartItem> cartItems, Cart cart, CreatePaymentCommand createPaymentCommand);

    Task<List<GetListInstallmentByCardResponse>> GetInstallments(string cardNumber, decimal price);
}
