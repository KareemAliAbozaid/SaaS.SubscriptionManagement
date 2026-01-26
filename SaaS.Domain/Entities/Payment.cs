using SaaS.Domain.Base;
using SaaS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaaS.Domain.Entities
{
    public class Payment : TenantEntity
    {
        public Guid SubscriptionId { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentStatus Status { get; private set; }
        public string StripePaymentIntentId { get; private set; }
        public DateTime PaymentDate { get; private set; }


        private Payment() { }


        public Payment(Guid organizationId, Guid subscriptionId, decimal amount, string stripePaymentIntentId)
        {
            OrganizationId = organizationId;
            SubscriptionId = subscriptionId;
            Amount = amount;
            StripePaymentIntentId = stripePaymentIntentId;
            Status = PaymentStatus.Pending;
            PaymentDate = DateTime.UtcNow;
        }


        public void MarkAsPaid()
        {
            Status = PaymentStatus.Paid;
        }


        public void MarkAsFailed()
        {
            Status = PaymentStatus.Failed;
        }
    }
}
