using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;
using SaaS.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace SaaS.Application.Services
{
    public class PaymentServiceApp : IPaymentServiceApp
    {
        private readonly IRepository<Payment> _payments;
        private readonly IUnitOfWork _uow;

        public PaymentServiceApp(IRepository<Payment> payments, IUnitOfWork uow)
        {
            _payments = payments;
            _uow = uow;
        }

        public async Task<Payment> CreatePaymentAsync(Guid organizationId, Guid subscriptionId, decimal amount, string stripePaymentIntentId)
        {
            var payment = new Payment(organizationId, subscriptionId, amount, stripePaymentIntentId);
            await _payments.AddAsync(payment);
            await _uow.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment> GetPaymentByStripeIntentAsync(string stripePaymentIntentId)
        {
            return await _payments.GetAsync(p => p.StripePaymentIntentId == stripePaymentIntentId);
        }

        public async Task UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status)
        {
            var payment = await _payments.GetByIdAsync(paymentId);
            if (payment == null) throw new KeyNotFoundException("Payment not found");

            if (status == PaymentStatus.Paid)
                payment.MarkAsPaid();
            else if (status == PaymentStatus.Failed)
                payment.MarkAsFailed();

            _payments.Update(payment);
            await _uow.SaveChangesAsync();
        }
    }
}
