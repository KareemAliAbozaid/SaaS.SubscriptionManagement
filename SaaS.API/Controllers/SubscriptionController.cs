using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS.Application.DTOs.subscription;
using SaaS.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace SaaS.API.Controllers
{
    [ApiController]
    [Route("api/subscriptions")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _service;
        private readonly ICurrentTenantService _tenant;

        public SubscriptionController(ISubscriptionService service, ICurrentTenantService tenant)
        {
            _service = service;
            _tenant = tenant;
        }

        [HttpGet("plans")]
        public async Task<IActionResult> Plans() => Ok(await _service.GetPlansAsync());

        [Authorize]
        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionDto dto)
        {
            var orgId = _tenant.OrganizationId;
            if (orgId == Guid.Empty) return Forbid();

            await _service.SubscribeAsync(orgId, dto);
            return Ok();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> MySubscription([FromQuery] Guid userId)
        {
            var orgId = _tenant.OrganizationId;
            if (orgId == Guid.Empty) return Forbid();

            var current = await _service.GetCurrentSubscriptionAsync(orgId, userId);
            return Ok(current);
        }
    }
}
