using Microsoft.EntityFrameworkCore;
using SubscriptionManagementAPI.Data;
using SubscriptionManagementAPI.DTOs;
using SubscriptionManagementAPI.Enums;
using SubscriptionManagementAPI.Interfaces;
using SubscriptionManagementAPI.Models;
using System.Text.Json;

namespace SubscriptionManagementAPI.Services
{
    public class UserSubscriptionService : IUserSubscriptionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;

        public UserSubscriptionService(ApplicationDbContext context, IPaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
        }

        public async Task<UserSubscriptionDto> CreateSubscriptionAsync(int userId, CreateUserSubscriptionDto createDto)
        {
            // Get the subscription plan
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == createDto.SubscriptionPlanId && p.IsActive);

            if (plan == null)
                throw new ArgumentException("Subscription plan not found or not active");

            // Process payment first
            var paymentRequest = new PaymentRequestDto
            {
                Amount = plan.Price,
                Currency = "USD",
                PaymentMethod = createDto.PaymentMethod,
                PaymentDetails = createDto.PaymentDetails
            };

            var paymentResult = await _paymentService.ProcessPaymentAsync(userId, paymentRequest);

            if (!paymentResult.Success)
                throw new InvalidOperationException($"Payment failed: {paymentResult.Message}");

            // Create subscription
            var startDate = DateTime.UtcNow;
            var endDate = startDate.AddDays(plan.DurationInDays);

            var subscription = new UserSubscription
            {
                UserId = userId,
                SubscriptionPlanId = plan.Id,
                StartDate = startDate,
                EndDate = endDate,
                Status = SubscriptionStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.UserSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            // Update payment with subscription ID
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.TransactionId == paymentResult.TransactionId);
            if (payment != null)
            {
                payment.UserSubscriptionId = subscription.Id;
                await _context.SaveChangesAsync();
            }

            return await MapToDtoAsync(subscription, plan);
        }

        public async Task<IEnumerable<UserSubscriptionDto>> GetUserSubscriptionsAsync(int userId)
        {
            var subscriptions = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            var result = new List<UserSubscriptionDto>();
            foreach (var subscription in subscriptions)
            {
                result.Add(await MapToDtoAsync(subscription, subscription.SubscriptionPlan));
            }

            return result;
        }

        public async Task<UserSubscriptionDto?> GetSubscriptionByIdAsync(int subscriptionId, int userId)
        {
            var subscription = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId && s.UserId == userId);

            return subscription != null ? await MapToDtoAsync(subscription, subscription.SubscriptionPlan) : null;
        }

        public async Task<bool> CancelSubscriptionAsync(int subscriptionId, int userId, CancelSubscriptionDto cancelDto)
        {
            var subscription = await _context.UserSubscriptions
                .FirstOrDefaultAsync(s => s.Id == subscriptionId && s.UserId == userId && s.Status == SubscriptionStatus.Active);

            if (subscription == null)
                return false;

            subscription.Status = SubscriptionStatus.Cancelled;
            subscription.CancelledAt = DateTime.UtcNow;
            subscription.CancellationReason = cancelDto.Reason;
            subscription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserSubscriptionDto>> GetActiveSubscriptionsAsync(int userId)
        {
            var subscriptions = await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .Where(s => s.UserId == userId &&
                           s.Status == SubscriptionStatus.Active &&
                           s.EndDate > DateTime.UtcNow)
                .OrderBy(s => s.EndDate)
                .ToListAsync();

            var result = new List<UserSubscriptionDto>();
            foreach (var subscription in subscriptions)
            {
                result.Add(await MapToDtoAsync(subscription, subscription.SubscriptionPlan));
            }

            return result;
        }

        private async Task<UserSubscriptionDto> MapToDtoAsync(UserSubscription subscription, SubscriptionPlan plan)
        {
            var features = new List<string>();
            if (!string.IsNullOrEmpty(plan.Features))
            {
                try
                {
                    features = JsonSerializer.Deserialize<List<string>>(plan.Features) ?? new List<string>();
                }
                catch
                {
                    features = new List<string>();
                }
            }

            return new UserSubscriptionDto
            {
                Id = subscription.Id,
                UserId = subscription.UserId,
                SubscriptionPlanId = subscription.SubscriptionPlanId,
                SubscriptionPlanName = plan.Name,
                Price = plan.Price,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                Status = subscription.Status,
                CreatedAt = subscription.CreatedAt,
                CancelledAt = subscription.CancelledAt,
                CancellationReason = subscription.CancellationReason,
                Features = features
            };
        }
    }
}
