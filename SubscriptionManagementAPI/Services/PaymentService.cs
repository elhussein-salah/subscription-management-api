using SubscriptionManagementAPI.DTOs;
using SubscriptionManagementAPI.Enums;
using SubscriptionManagementAPI.Interfaces;
using SubscriptionManagementAPI.Models;
using SubscriptionManagementAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace SubscriptionManagementAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly Random _random;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
            _random = new Random();
        }

        public async Task<PaymentResponseDto> ProcessPaymentAsync(int userId, PaymentRequestDto paymentRequest)
        {
            // Create payment record
            var payment = new Payment
            {
                UserId = userId,
                Amount = paymentRequest.Amount,
                Currency = paymentRequest.Currency,
                Status = PaymentStatus.Pending,
                PaymentMethod = paymentRequest.PaymentMethod,
                PaymentDetails = paymentRequest.PaymentDetails != null ? JsonSerializer.Serialize(paymentRequest.PaymentDetails) : string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // Simulate dummy payment processing
            await Task.Delay(1000); // Simulate processing time

            var success = SimulatePaymentProcessing();
            var transactionId = GenerateTransactionId();

            payment.TransactionId = transactionId;
            payment.ProcessedAt = DateTime.UtcNow;

            if (success)
            {
                payment.Status = PaymentStatus.Success;
                await _context.SaveChangesAsync();

                return new PaymentResponseDto
                {
                    Success = true,
                    TransactionId = transactionId,
                    Status = PaymentStatus.Success,
                    Message = "Payment processed successfully",
                    ProcessedAt = payment.ProcessedAt.Value
                };
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                payment.FailureReason = "Insufficient funds or card declined";
                await _context.SaveChangesAsync();

                return new PaymentResponseDto
                {
                    Success = false,
                    TransactionId = transactionId,
                    Status = PaymentStatus.Failed,
                    Message = "Payment failed: Insufficient funds or card declined",
                    ProcessedAt = payment.ProcessedAt.Value
                };
            }
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.Id == paymentId);

            return payment != null ? MapToDto(payment) : null;
        }

        public async Task<IEnumerable<PaymentDto>> GetUserPaymentsAsync(int userId)
        {
            var payments = await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return payments.Select(MapToDto);
        }

        public async Task<PaymentResponseDto> RefundPaymentAsync(int paymentId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.Id == paymentId && p.Status == PaymentStatus.Success);

            if (payment == null)
            {
                return new PaymentResponseDto
                {
                    Success = false,
                    Message = "Payment not found or cannot be refunded",
                    Status = PaymentStatus.Failed,
                    ProcessedAt = DateTime.UtcNow
                };
            }

            // Simulate refund processing
            await Task.Delay(500);

            payment.Status = PaymentStatus.Refunded;
            payment.ProcessedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new PaymentResponseDto
            {
                Success = true,
                TransactionId = payment.TransactionId,
                Status = PaymentStatus.Refunded,
                Message = "Refund processed successfully",
                ProcessedAt = payment.ProcessedAt.Value
            };
        }

        private bool SimulatePaymentProcessing()
        {
            // 85% success rate for dummy payments
            return _random.NextDouble() < 0.85;
        }

        private string GenerateTransactionId()
        {
            return $"TXN_{DateTime.UtcNow:yyyyMMdd}_{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }

        private static PaymentDto MapToDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                UserId = payment.UserId,
                UserSubscriptionId = payment.UserSubscriptionId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                TransactionId = payment.TransactionId,
                PaymentMethod = payment.PaymentMethod,
                CreatedAt = payment.CreatedAt,
                ProcessedAt = payment.ProcessedAt,
                FailureReason = payment.FailureReason
            };
        }
    }
}
