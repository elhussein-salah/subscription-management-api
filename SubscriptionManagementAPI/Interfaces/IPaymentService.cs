using SubscriptionManagementAPI.DTOs;

namespace SubscriptionManagementAPI.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(int userId, PaymentRequestDto paymentRequest);
        Task<PaymentDto?> GetPaymentByIdAsync(int paymentId);
        Task<IEnumerable<PaymentDto>> GetUserPaymentsAsync(int userId);
        Task<PaymentResponseDto> RefundPaymentAsync(int paymentId);
    }
}
