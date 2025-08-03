using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionManagementAPI.DTOs;
using SubscriptionManagementAPI.Interfaces;
using System.Security.Claims;

namespace SubscriptionManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class PlansController : ControllerBase
    {
        private readonly ISubscriptionPlanService _planService;

        public PlansController(ISubscriptionPlanService planService)
        {
            _planService = planService;
        }

        /// <summary>
        /// Get all subscription plans
        /// </summary>
        /// <returns>List of all active subscription plans</returns>
        /// <response code="200">Successfully retrieved subscription plans</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<SubscriptionPlanDto>>), 200)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<SubscriptionPlanDto>>>> GetAllPlans()
        {
            try
            {
                var plans = await _planService.GetAllPlansAsync();
                return Ok(ApiResponseDto<IEnumerable<SubscriptionPlanDto>>.SuccessResult(plans, "Subscription plans retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving subscription plans"));
            }
        }

        /// <summary>
        /// Get subscription plan by ID
        /// </summary>
        /// <param name="id">Plan ID</param>
        /// <returns>Subscription plan details</returns>
        /// <response code="200">Successfully retrieved subscription plan</response>
        /// <response code="404">Plan not found</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponseDto<SubscriptionPlanDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        public async Task<ActionResult<ApiResponseDto<SubscriptionPlanDto>>> GetPlanById(int id)
        {
            try
            {
                var plan = await _planService.GetPlanByIdAsync(id);
                if (plan == null)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Subscription plan not found"));
                }

                return Ok(ApiResponseDto<SubscriptionPlanDto>.SuccessResult(plan, "Subscription plan retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving the subscription plan"));
            }
        }

        /// <summary>
        /// Create a new subscription plan (Admin only)
        /// </summary>
        /// <param name="createPlanDto">Plan creation details</param>
        /// <returns>Created subscription plan</returns>
        /// <response code="201">Plan created successfully</response>
        /// <response code="400">Invalid input</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<SubscriptionPlanDto>), 201)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<SubscriptionPlanDto>>> CreatePlan([FromBody] CreateSubscriptionPlanDto createPlanDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponseDto<object>.ErrorResult("Validation failed", errors));
                }

                var plan = await _planService.CreatePlanAsync(createPlanDto);
                return CreatedAtAction(nameof(GetPlanById), new { id = plan.Id },
                    ApiResponseDto<SubscriptionPlanDto>.SuccessResult(plan, "Subscription plan created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while creating the subscription plan"));
            }
        }

        /// <summary>
        /// Update subscription plan (Admin only)
        /// </summary>
        /// <param name="id">Plan ID</param>
        /// <param name="updatePlanDto">Plan update details</param>
        /// <returns>Updated subscription plan</returns>
        /// <response code="200">Plan updated successfully</response>
        /// <response code="400">Invalid input</response>
        /// <response code="404">Plan not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<SubscriptionPlanDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<SubscriptionPlanDto>>> UpdatePlan(int id, [FromBody] UpdateSubscriptionPlanDto updatePlanDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponseDto<object>.ErrorResult("Validation failed", errors));
                }

                var plan = await _planService.UpdatePlanAsync(id, updatePlanDto);
                if (plan == null)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Subscription plan not found"));
                }

                return Ok(ApiResponseDto<SubscriptionPlanDto>.SuccessResult(plan, "Subscription plan updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while updating the subscription plan"));
            }
        }

        /// <summary>
        /// Delete/Disable subscription plan (Admin only)
        /// </summary>
        /// <param name="id">Plan ID</param>
        /// <returns>Success message</returns>
        /// <response code="200">Plan disabled successfully</response>
        /// <response code="404">Plan not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<object>>> DeletePlan(int id)
        {
            try
            {
                var result = await _planService.DeletePlanAsync(id);
                if (!result)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Subscription plan not found"));
                }

                return Ok(ApiResponseDto<object>.SuccessResult(null, "Subscription plan disabled successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while disabling the subscription plan"));
            }
        }
    }
}
