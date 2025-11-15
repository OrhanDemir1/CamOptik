using Application.Features.Payments.Commands;
using Application.Features.Payments.Queries.GetListInstallmentByCard;
using Infrastructure.Adapters.PaymentService.Iyzico;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class PaymentsController : BaseController
{
    [HttpGet]
    public async Task<ActionResult<CreatedPaymentResponse>> Pay([FromQuery] CreatePaymentCommand command)
    {
        command.IpAddress = getIpAddress();
        CreatedPaymentResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("GetListInstallment")]
    public async Task<ActionResult<List<GetListInstallmentByCardResponse>>> GetListInstallment([FromQuery] string binNumber, [FromQuery] decimal price)
    {
        GetListInstallmentByCardPaymentQuery query = new() { BinNumber = binNumber, Price = price };

        List<GetListInstallmentByCardResponse> response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult> PayCallBack([FromForm] IFormCollection collections)
    {
        CallbackData data = new(
            Status: collections["status"],
            PaymentId: collections["paymentId"],
            ConversationData: collections["conversationData"],
            ConversationId: collections["conversationId"],
            MdStatus: collections["mdStatus"]);

        if (data.Status != "success")
        {
            return BadRequest("Ödeme başarısız oldu!");
        }

        return Ok();
    }
}
