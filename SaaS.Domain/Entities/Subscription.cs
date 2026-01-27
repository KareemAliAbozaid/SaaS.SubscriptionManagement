using SaaS.Domain.Base;
using SaaS.Domain.Enums;
using System;

namespace SaaS.Domain.Entities
{
    public class Subscription : TenantEntity
    {
        public Guid UserId { get; private set; }
        public Guid PlanId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public SubscriptionStatus Status { get; private set; }
        public bool AutoRenew { get; private set; }


        private Subscription() { }


        public Subscription(Guid organizationId, Guid userId, Guid planId, int durationInDays)
        {
            OrganizationId = organizationId;
            UserId = userId;
            PlanId = planId;
            StartDate = DateTime.UtcNow;
            EndDate = StartDate.AddDays(durationInDays);
            Status = SubscriptionStatus.Active;
            AutoRenew = true;
        }


        public bool IsExpired() => DateTime.UtcNow > EndDate;


        public void MarkAsFailed()
        {
            Status = SubscriptionStatus.Failed;
            AutoRenew = false;
        }
    }
}
