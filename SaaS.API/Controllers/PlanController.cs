using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS.Application.DTOs.subscription;
using SaaS.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace SaaS.API.Controllers
{
    [ApiController]
    [Route("api/plans")]
    public class PlanController : ControllerBase
    {
        private readonly IPlanService _plans;

        public PlanController(IPlanService plans)
        {
            _plans = plans;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _plans.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id) => Ok(await _plans.GetByIdAsync(id));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlanDto dto)
        {
            var created = await _plans.CreateAsync(dto);
            return Ok(created);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _plans.DeleteAsync(id);
            return NoContent();
        }
    }
}
