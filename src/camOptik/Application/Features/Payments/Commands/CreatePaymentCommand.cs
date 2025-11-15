using Application.Features.Carts.Rules;
using Application.Features.CustomerAddresses.Rules;
using Application.Features.Customers.Rules;
using Application.Features.Payments.Constants;
using Application.Services.PaymentService;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Transaction;
using NArchitecture.Core.Persistence.Paging;
using static Application.Features.Payments.Constants.PaymentsOperationClaims;

namespace Application.Features.Payments.Commands;
public class CreatePaymentCommand : IRequest<CreatedPaymentResponse>, ITransactionalRequest //ISecuredRequest,
{// TODO -> BURASI PAYMENT İŞLEMİ BİTİNCE TEKRARDAN DÜZENLENİP QUERY İŞLEMLERİ VS HALLEDİLECEK.
 //public required Guid CartId { get; set; }
 //public required Guid CustomerAddressIdShipping { get; set; }
 //public required Guid CustomerAddressIdBilling { get; set; }
 //public required string CardHolderName { get; set; }
 //public required string CardNumber { get; set; }
 //public required string ExpireMonth { get; set; }
 //public required string ExpireYear { get; set; }
 //public required string Cvc { get; set; }
 //public required int RegisterCard { get; set; } // kayıtlı olsun mu kart.
 //public required string IdentityNumber { get; set; }
 //public required string LastLoginDate { get; set; }
 //public required int InstallmentNumber { get; set; } // taksit sayısı -> TODO -> burası API'dan çağrılacak. kullanıcının girdiği kart'a göre API'den kontrol edecez. kaç taksit yapabiliyormuş
 public required string IpAddress { get; set; }

    //public string[] Roles => [Admin, Write, PaymentsOperationClaims.Customer, PaymentsOperationClaims.Create];

    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatedPaymentResponse>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentService _paymentService;

        private readonly ICartRepository _cartRepository;
        private readonly ICustomerAddressRepository _customerAddressRepository;
        private readonly ICartItemRepository _cartItemRepository;

        private readonly CartBusinessRules _cartBusinessRules;
        private readonly CustomerAddressBusinessRules _customerAddressBusinessRules;

        public CreatePaymentCommandHandler(IMapper mapper, IPaymentService paymentService, ICartRepository cartRepository,
                                           ICustomerAddressRepository customerAddressRepository, ICartItemRepository cartItemRepository,
                                           CartBusinessRules cartBusinessRules, CustomerAddressBusinessRules customerAddressBusinessRules)
        {
            _mapper = mapper;
            _paymentService = paymentService;

            _cartRepository = cartRepository;
            _customerAddressRepository = customerAddressRepository;
            _cartItemRepository = cartItemRepository;

            _cartBusinessRules = cartBusinessRules;
            _customerAddressBusinessRules = customerAddressBusinessRules;
        }

        public async Task<CreatedPaymentResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {

            //Cart? cart = await _cartRepository.GetAsync(
            //    predicate: c => c.Id == request.CartId,
            //    cancellationToken: cancellationToken
            //    );
            //await _cartBusinessRules.CartShouldExistWhenSelected(cart);

            //IPaginate<CartItem> cartItems = await _cartItemRepository.GetListAsync(
            //    predicate: ci => ci.CartId == cart.Id,
            //    include: ci => ci.Include(ci => ci.Product).ThenInclude(p => p.Category),
            //    cancellationToken: cancellationToken
            //    );

            //CustomerAddress? customerAddressBilling = await _customerAddressRepository.GetAsync(
            //    predicate: ca => ca.Id == request.CustomerAddressIdBilling,
            //    include: ca => ca.Include(ca => ca.Customer).ThenInclude(c => c.User).Include(ca => ca.Address).ThenInclude(a => a.Street).ThenInclude(s => s.Neighbourhood).ThenInclude(n => n.County).ThenInclude(c => c.City),
            //    cancellationToken: cancellationToken
            //    );
            //await _customerAddressBusinessRules.CustomerAddressShouldExistWhenSelected(customerAddressBilling);

            //CustomerAddress? customerAddressShipping = await _customerAddressRepository.GetAsync(
            //    predicate: ca => ca.Id == request.CustomerAddressIdShipping,
            //    include: ca => ca.Include(ca => ca.Address).ThenInclude(a => a.Street).ThenInclude(s => s.Neighbourhood).ThenInclude(n => n.County).ThenInclude(c => c.City),
            //    cancellationToken: cancellationToken
            //    );
            //await _customerAddressBusinessRules.CustomerAddressShouldExistWhenSelected(customerAddressShipping);

            //var payment = await _paymentService.Pay(customerAddressBilling.Customer, customerAddressBilling, customerAddressShipping, cartItems.Items.ToList(), cart, request);
            var payment = await _paymentService.Pay(new Domain.Entities.Customer(), new CustomerAddress(), new CustomerAddress(), new List<CartItem>(), new Cart(), request);

            //CreatedPaymentResponse response = _mapper.Map<CreatedPaymentResponse>(payment);
            return payment;
        }
    }
}
