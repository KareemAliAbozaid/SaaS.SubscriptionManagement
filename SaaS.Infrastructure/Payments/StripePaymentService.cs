using Microsoft.Extensions.Configuration;
using SaaS.Application.Interfaces;
using SaaS.Domain.Enums;
using Stripe;

namespace SaaS.Infrastructure.Payments
{
    public class StripePaymentService : IPaymentService
    {
        private readonly string _secretKey;

        public StripePaymentService(IConfiguration configuration)
        {
            _secretKey = configuration["Stripe:SecretKey"] ?? throw new ArgumentNullException("Stripe SecretKey is not configured.");
            StripeConfiguration.ApiKey = _secretKey;
        }
        public async Task<string> CreatePaymentIntentAsync(Domain.Entities.Subscription subscription, decimal amount, string currency = "usd")
        {
            if (subscription == null) throw new ArgumentNullException(nameof(subscription));
            if (amount <= 0) throw new ArgumentException("Amount must be greater than 0", nameof(amount));

            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(amount * 100), // convert to cents
                Currency = currency,
                Metadata = new Dictionary<string, string>
                {
                    { "subscriptionId", subscription.Id.ToString() },
                    { "organizationId", subscription.OrganizationId.ToString() }
                }
            };

            var service = new PaymentIntentService();
            var intent = await service.CreateAsync(options);

            return intent.ClientSecret;
        }

        public async Task<bool> HandleWebhookAsync(string json, string sigHeader, string webhookSecret, IPaymentServiceApp paymentServiceApp)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(json, sigHeader, webhookSecret);

                switch (stripeEvent.Type)
                {
                    case "payment_intent.succeeded":
                        var succeededIntent = stripeEvent.Data.Object as PaymentIntent;
                        if (succeededIntent != null)
                        {
                            var payment = await paymentServiceApp.GetPaymentByStripeIntentAsync(succeededIntent.Id);
                            if (payment != null)
                            {
                                // Update payment status to Paid
                                await paymentServiceApp.UpdatePaymentStatusAsync(payment.Id, PaymentStatus.Paid);
                                // TODO: Mark subscription as active or extend expiry
                            }
                        }
                        return true;

                    case "payment_intent.payment_failed":
                        var failedIntent = stripeEvent.Data.Object as PaymentIntent;
                        if (failedIntent != null)
                        {
                            var payment = await paymentServiceApp.GetPaymentByStripeIntentAsync(failedIntent.Id);
                            if (payment != null)
                            {
                                // Update payment status to Failed
                                await paymentServiceApp.UpdatePaymentStatusAsync(payment.Id, PaymentStatus.Failed);
                                // TODO: Mark subscription as failed or notify user
                            }
                        }
                        return true;

                    default:
                        // Ignore other events
                        return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Webhook error: {ex.Message}");
                return false;
            }
        }
    }
}
