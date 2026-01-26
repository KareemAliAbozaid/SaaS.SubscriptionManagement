using SaaS.Domain.Base;
using SaaS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaaS.Domain.Entities
{
    public class Subscription : TenantEntity
    {
        public Guid PlanId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public SubscriptionStatus Status { get; private set; }
        public bool AutoRenew { get; private set; }


        private Subscription() { }


        public Subscription(Guid organizationId, Guid planId, int durationInDays)
        {
            OrganizationId = organizationId;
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
