using System;

namespace SaaS.Application.DTOs.subscription
{
    public class CreatePlanDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public string StripePriceId { get; set; }
    }
}
