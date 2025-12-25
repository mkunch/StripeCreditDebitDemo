
namespace StripeDebitCreditDemo.Models
{
    public class PaymentRequest
    {
        public long Amount { get; set; } // in cents
        public string Currency { get; set; } = "usd";
        public string PaymentMethodId { get; set; } = "";
    }
}
