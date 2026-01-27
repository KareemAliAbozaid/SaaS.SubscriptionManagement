using SaaS.Domain.Entities;
using System.Threading.Tasks;

namespace SaaS.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentIntentAsync(Subscription subscription, decimal amount, string currency = "usd");
        Task<bool> HandleWebhookAsync(string json, string sigHeader, string webhookSecret, IPaymentServiceApp paymentServiceApp);
    }
}
