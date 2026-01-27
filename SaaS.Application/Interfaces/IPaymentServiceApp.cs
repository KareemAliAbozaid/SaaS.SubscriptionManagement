using SaaS.Domain.Entities;


namespace SaaS.Application.Interfaces
{
    public interface IPaymentServiceApp
    {
        Task<Payment> CreatePaymentAsync(Guid organizationId, Guid subscriptionId, decimal amount, string stripePaymentIntentId);
        Task<Payment> GetPaymentByStripeIntentAsync(string stripePaymentIntentId);
        Task UpdatePaymentStatusAsync(Guid paymentId, SaaS.Domain.Enums.PaymentStatus status);
    }
}
