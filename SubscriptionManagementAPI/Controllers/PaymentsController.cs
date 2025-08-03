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
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        /// <summary>
        /// Process a dummy payment (for testing purposes)
        /// </summary>
        /// <param name="paymentRequest">Payment details</param>
        /// <returns>Payment processing result</returns>
        /// <response code="200">Payment processed successfully</response>
        /// <response code="400">Invalid payment details or payment failed</response>
        /// <response code="401">Unauthorized</response>
        [HttpPost("process")]
        [ProducesResponseType(typeof(ApiResponseDto<PaymentResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> ProcessPayment([FromBody] PaymentRequestDto paymentRequest)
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
                var result = await _paymentService.ProcessPaymentAsync(userId, paymentRequest);

                if (result.Success)
                {
                    return Ok(ApiResponseDto<PaymentResponseDto>.SuccessResult(result, "Payment processed successfully"));
                }
                else
                {
                    return BadRequest(ApiResponseDto<PaymentResponseDto>.ErrorResult(result.Message, new List<string> { result.Message }));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while processing the payment"));
            }
        }

        /// <summary>
        /// Get payment by ID
        /// </summary>
        /// <param name="id">Payment ID</param>
        /// <returns>Payment details</returns>
        /// <response code="200">Successfully retrieved payment</response>
        /// <response code="404">Payment not found</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponseDto<PaymentDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<PaymentDto>>> GetPaymentById(int id)
        {
            try
            {
                var payment = await _paymentService.GetPaymentByIdAsync(id);

                if (payment == null)
                {
                    return NotFound(ApiResponseDto<object>.ErrorResult("Payment not found"));
                }

                // Check if user can access this payment
                var userId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                if (payment.UserId != userId && userRole != "Admin")
                {
                    return Forbid();
                }

                return Ok(ApiResponseDto<PaymentDto>.SuccessResult(payment, "Payment retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving the payment"));
            }
        }

        /// <summary>
        /// Get current user's payments
        /// </summary>
        /// <returns>List of user's payments</returns>
        /// <response code="200">Successfully retrieved payments</response>
        /// <response code="401">Unauthorized</response>
        [HttpGet("my-payments")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<PaymentDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<PaymentDto>>>> GetMyPayments()
        {
            try
            {
                var userId = GetCurrentUserId();
                var payments = await _paymentService.GetUserPaymentsAsync(userId);
                return Ok(ApiResponseDto<IEnumerable<PaymentDto>>.SuccessResult(payments, "Payments retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving payments"));
            }
        }

        /// <summary>
        /// Get payments for a specific user (Admin only)
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>List of user's payments</returns>
        /// <response code="200">Successfully retrieved payments</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<IEnumerable<PaymentDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<IEnumerable<PaymentDto>>>> GetUserPayments(int userId)
        {
            try
            {
                var payments = await _paymentService.GetUserPaymentsAsync(userId);
                return Ok(ApiResponseDto<IEnumerable<PaymentDto>>.SuccessResult(payments, "User payments retrieved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while retrieving user payments"));
            }
        }

        /// <summary>
        /// Refund a payment (Admin only)
        /// </summary>
        /// <param name="id">Payment ID</param>
        /// <returns>Refund processing result</returns>
        /// <response code="200">Refund processed successfully</response>
        /// <response code="400">Payment cannot be refunded</response>
        /// <response code="404">Payment not found</response>
        /// <response code="401">Unauthorized</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPost("{id}/refund")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponseDto<PaymentResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 400)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 404)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 401)]
        [ProducesResponseType(typeof(ApiResponseDto<object>), 403)]
        public async Task<ActionResult<ApiResponseDto<PaymentResponseDto>>> RefundPayment(int id)
        {
            try
            {
                var result = await _paymentService.RefundPaymentAsync(id);

                if (result.Success)
                {
                    return Ok(ApiResponseDto<PaymentResponseDto>.SuccessResult(result, "Refund processed successfully"));
                }
                else
                {
                    return BadRequest(ApiResponseDto<PaymentResponseDto>.ErrorResult(result.Message, new List<string> { result.Message }));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDto<object>.ErrorResult("An error occurred while processing the refund"));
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
