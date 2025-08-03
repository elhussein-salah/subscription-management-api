using SubscriptionManagementAPI.DTOs;

namespace SubscriptionManagementAPI.Interfaces
{
    public interface IUserSubscriptionService
    {
        Task<UserSubscriptionDto> CreateSubscriptionAsync(int userId, CreateUserSubscriptionDto createDto);
        Task<IEnumerable<UserSubscriptionDto>> GetUserSubscriptionsAsync(int userId);
        Task<UserSubscriptionDto?> GetSubscriptionByIdAsync(int subscriptionId, int userId);
        Task<bool> CancelSubscriptionAsync(int subscriptionId, int userId, CancelSubscriptionDto cancelDto);
        Task<IEnumerable<UserSubscriptionDto>> GetActiveSubscriptionsAsync(int userId);
    }
}
