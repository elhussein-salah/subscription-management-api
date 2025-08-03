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
    public class SubscriptionsController : ControllerBase
    {
        private readonly IUserSubscriptionService _subscriptionService;

        public SubscriptionsController(IUserSubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        /// <summary>
        /// Create a new subscription for the authenticated user
        /// </summary>
        /// <param name="createDto">Subscription creation details</param>
        /// <returns>Created subscription with payment confirmation</returns>
        /// <response code="201">Subscription created successfully</response>
        /// <response code="400">Invalid input or payment failed</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponseDto<UserSubscriptionDto>), 201)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<UserSubscriptionDto>>> CreateSubscription([FromBody] CreateUserSubscriptionDto createDto)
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

                var userId = GetCurrentUserId();
                var subscription = await _subscriptionService.CreateSubscriptionAsync(userId, createDto);

                return CreatedAtAction(nameof(GetSubscriptionById), new { id = subscription.Id },
                    ApiResponseDto<UserSubscriptionDto>.SuccessResult(subscription, "Subscription created successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseDto<object>.ErrorResult(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponseDto<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while creating the subscription"));
            }
        }

        /// <summary>
        /// Get all subscriptions for a specific user
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>List of user's subscriptions</returns>
        /// <response code="200">Successfully retrieved subscriptions</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Cannot access other user's subscriptions</response>
        [HttpGet("{userId}")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<UserSubscriptionDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserSubscriptionDto>>>> GetUserSubscriptions(int userId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                // Users can only access their own subscriptions, admins can access any
                if (currentUserId != userId && userRole != "Admin")
                {
                    return Forbid();
                }

                var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);
                return Ok(ApiResponseDto<IEnumerable<UserSubscriptionDto>>.SuccessResult(subscriptions, "Subscriptions retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving subscriptions"));
            }
        }

        /// <summary>
        /// Get current user's subscriptions
        /// </summary>
        /// <returns>List of current user's subscriptions</returns>
        /// <response code="200">Successfully retrieved subscriptions</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("my-subscriptions")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<UserSubscriptionDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserSubscriptionDto>>>> GetMySubscriptions()
        {
            try
            {
                var userId = GetCurrentUserId();
                var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);
                return Ok(ApiResponseDto<IEnumerable<UserSubscriptionDto>>.SuccessResult(subscriptions, "Subscriptions retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving subscriptions"));
            }
        }

        /// <summary>
        /// Get current user's active subscriptions
        /// </summary>
        /// <returns>List of current user's active subscriptions</returns>
        /// <response code="200">Successfully retrieved active subscriptions</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("my-active-subscriptions")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<UserSubscriptionDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<UserSubscriptionDto>>>> GetMyActiveSubscriptions()
        {
            try
            {
                var userId = GetCurrentUserId();
                var subscriptions = await _subscriptionService.GetActiveSubscriptionsAsync(userId);
                return Ok(ApiResponseDto<IEnumerable<UserSubscriptionDto>>.SuccessResult(subscriptions, "Active subscriptions retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving active subscriptions"));
            }
        }

        /// <summary>
        /// Get subscription by ID
        /// </summary>
        /// <param name="id">Subscription ID</param>
        /// <returns>Subscription details</returns>
        /// <response code="200">Successfully retrieved subscription</response>
        /// <response code="404">Subscription not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Cannot access other user's subscription</response>
        [HttpGet("subscription/{id}")]
        [ProducesResponseType(typeof(ApiResponseDto<UserSubscriptionDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<UserSubscriptionDto>>> GetSubscriptionById(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var subscription = await _subscriptionService.GetSubscriptionByIdAsync(id, userId);

                if (subscription == null)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Subscription not found"));
                }

                return Ok(ApiResponseDto<UserSubscriptionDto>.SuccessResult(subscription, "Subscription retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving the subscription"));
            }
        }

        /// <summary>
        /// Cancel a subscription
        /// </summary>
        /// <param name="id">Subscription ID</param>
        /// <param name="cancelDto">Cancellation details</param>
        /// <returns>Success message</returns>
        /// <response code="200">Subscription cancelled successfully</response>
        /// <response code="400">Invalid input</response>
        /// <response code="404">Subscription not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Cannot cancel other user's subscription</response>
        [HttpPost("subscription/{id}/cancel")]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<object>>> CancelSubscription(int id, [FromBody] CancelSubscriptionDto cancelDto)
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

                var userId = GetCurrentUserId();
                var result = await _subscriptionService.CancelSubscriptionAsync(id, userId, cancelDto);

                if (!result)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Subscription not found or cannot be cancelled"));
                }

                return Ok(ApiResponseDto<object>.SuccessResult(null, "Subscription cancelled successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while cancelling the subscription"));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                throw new UnauthorizedAccessException("Invalid user token");
            }
            return userId;
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        }
    }
}
