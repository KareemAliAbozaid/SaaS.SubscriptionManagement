using System;

namespace SaaS.Application.DTOs.payment
{
    public class PaymentResultDto
    {
        public string ClientSecret { get; set; }
        public string PaymentIntentId { get; set; }
    }
}
