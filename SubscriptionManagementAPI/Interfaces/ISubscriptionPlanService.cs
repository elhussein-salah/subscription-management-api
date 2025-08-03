using SubscriptionManagementAPI.DTOs;

namespace SubscriptionManagementAPI.Interfaces
{
    public interface ISubscriptionPlanService
    {
        Task<IEnumerable<SubscriptionPlanDto>> GetAllPlansAsync();
        Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id);
        Task<SubscriptionPlanDto> CreatePlanAsync(CreateSubscriptionPlanDto createPlanDto);
        Task<SubscriptionPlanDto?> UpdatePlanAsync(int id, UpdateSubscriptionPlanDto updatePlanDto);
        Task<bool> DeletePlanAsync(int id);
        Task<bool> TogglePlanStatusAsync(int id);
    }
}
