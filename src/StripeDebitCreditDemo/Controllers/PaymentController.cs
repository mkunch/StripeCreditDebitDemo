
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace StripeDebitCreditDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly Services.StripePaymentService _stripeService;

        public PaymentController(Services.StripePaymentService stripeService)
        {
            _stripeService = stripeService;
        }

        [HttpPost("charge")]
        public async Task<IActionResult> Charge([FromBody] Models.PaymentRequest request)
        {
            var result = await _stripeService.CreateChargeAsync(request.Amount, request.Currency, request.PaymentMethodId);
            return Ok(result);
        }

        [HttpPost("refund")]
        public async Task<IActionResult> Refund([FromBody] Models.RefundRequest request)
        {
            var result = await _stripeService.RefundChargeAsync(request.ChargeId);
            return Ok(result);
        }
    }
}
