using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SaaS.Application.DTOs.payment;
using SaaS.Application.Interfaces;
using SaaS.Domain.Entities;
using System;
using System.IO;
using System.Threading.Tasks;

namespace SaaS.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentServiceApp _paymentServiceApp;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IConfiguration _configuration;

        public PaymentsController(
            IPaymentService paymentService,
            IPaymentServiceApp paymentServiceApp,
            ISubscriptionService subscriptionService,
            IConfiguration configuration)
        {
            _paymentService = paymentService;
            _paymentServiceApp = paymentServiceApp;
            _subscriptionService = subscriptionService;
            _configuration = configuration;
        }

        [Authorize]
        [HttpPost("create-intent/{subscriptionId}")]
        public async Task<IActionResult> CreateIntent(Guid subscriptionId, [FromBody] CreatePaymentDto dto)
        {
            var subscription = await _subscriptionService.GetSubscriptionByIdAsync(subscriptionId);
            if (subscription == null) return NotFound("Subscription not found");

            // Compute amount: use dto.Amount if provided, otherwise derive from plan
            var amount = dto.Amount > 0 ? dto.Amount : 0m;
            if (amount <= 0) return BadRequest("Amount must be greater than 0");

            try
            {
                // Create Stripe PaymentIntent
                var clientSecret = await _paymentService.CreatePaymentIntentAsync(subscription, amount, dto.Currency);

                // Extract PaymentIntent ID from clientSecret (format: pi_xxx_secret_yyy)
                var paymentIntentId = clientSecret.Split('_')[0] + "_" + clientSecret.Split('_')[1];

                // Persist payment record with Pending status
                var payment = await _paymentServiceApp.CreatePaymentAsync(
                    subscription.OrganizationId,
                    subscriptionId,
                    amount,
                    paymentIntentId
                );

                // Return client secret to client so they can confirm payment via Stripe.js
                return Ok(new PaymentResultDto { ClientSecret = clientSecret });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();
            var sigHeader = Request.Headers["Stripe-Signature"].ToString();
            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            var handled = await _paymentService.HandleWebhookAsync(json, sigHeader, webhookSecret, _paymentServiceApp);
            if (handled) return Ok();
            return BadRequest();
        }
    }
}
