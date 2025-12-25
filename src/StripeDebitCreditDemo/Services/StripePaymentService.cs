
using Microsoft.Extensions.Configuration;
using Stripe;
using System.Threading.Tasks;

namespace StripeDebitCreditDemo.Services
{
    public class StripePaymentService
    {
        public StripePaymentService(IConfiguration config)
        {
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
        }

        public async Task<Charge> CreateChargeAsync(long amount, string currency, string paymentMethodId)
        {
            var options = new ChargeCreateOptions
            {
                Amount = amount,
                Currency = currency,
                PaymentMethod = paymentMethodId,
                Confirm = true,
            };
            var service = new ChargeService();
            return await service.CreateAsync(options);
        }

        public async Task<Refund> RefundChargeAsync(string chargeId)
        {
            var options = new RefundCreateOptions { Charge = chargeId };
            var service = new RefundService();
            return await service.CreateAsync(options);
        }
    }
}
