using SaaS.Domain.Base;

namespace SaaS.Domain.Entities
{
    public class SubscriptionPlan : BaseEntity
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int DurationInDays { get; private set; }
        public string StripePriceId { get; private set; }


        private SubscriptionPlan() { }


        public SubscriptionPlan(string name, decimal price, int durationInDays, string stripePriceId)
        {
            Name = name;
            Price = price;
            DurationInDays = durationInDays;
            StripePriceId = stripePriceId;
        }
    }
}
