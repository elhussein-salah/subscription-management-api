using Microsoft.EntityFrameworkCore;
using SubscriptionManagementAPI.Data;
using SubscriptionManagementAPI.DTOs;
using SubscriptionManagementAPI.Interfaces;
using SubscriptionManagementAPI.Models;
using System.Text.Json;

namespace SubscriptionManagementAPI.Services
{
    public class SubscriptionPlanService : ISubscriptionPlanService
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionPlanService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubscriptionPlanDto>> GetAllPlansAsync()
        {
            var plans = await _context.SubscriptionPlans
                .Where(p => p.IsActive)
                .OrderBy(p => p.Price)
                .ToListAsync();

            return plans.Select(MapToDto);
        }

        public async Task<SubscriptionPlanDto?> GetPlanByIdAsync(int id)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            return plan != null ? MapToDto(plan) : null;
        }

        public async Task<SubscriptionPlanDto> CreatePlanAsync(CreateSubscriptionPlanDto createPlanDto)
        {
            var plan = new SubscriptionPlan
            {
                Name = createPlanDto.Name,
                Description = createPlanDto.Description,
                Price = createPlanDto.Price,
                DurationInDays = createPlanDto.DurationInDays,
                Features = JsonSerializer.Serialize(createPlanDto.Features),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.SubscriptionPlans.Add(plan);
            await _context.SaveChangesAsync();

            return MapToDto(plan);
        }

        public async Task<SubscriptionPlanDto?> UpdatePlanAsync(int id, UpdateSubscriptionPlanDto updatePlanDto)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (plan == null)
                return null;

            if (!string.IsNullOrEmpty(updatePlanDto.Name))
                plan.Name = updatePlanDto.Name;

            if (updatePlanDto.Description != null)
                plan.Description = updatePlanDto.Description;

            if (updatePlanDto.Price.HasValue)
                plan.Price = updatePlanDto.Price.Value;

            if (updatePlanDto.DurationInDays.HasValue)
                plan.DurationInDays = updatePlanDto.DurationInDays.Value;

            if (updatePlanDto.Features != null)
                plan.Features = JsonSerializer.Serialize(updatePlanDto.Features);

            plan.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(plan);
        }

        public async Task<bool> DeletePlanAsync(int id)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return false;

            // Soft delete
            plan.IsActive = false;
            plan.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TogglePlanStatusAsync(int id)
        {
            var plan = await _context.SubscriptionPlans
                .FirstOrDefaultAsync(p => p.Id == id);

            if (plan == null)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        private static SubscriptionPlanDto MapToDto(SubscriptionPlan plan)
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

            return new SubscriptionPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationInDays = plan.DurationInDays,
                Features = features,
                CreatedAt = plan.CreatedAt,
                UpdatedAt = plan.UpdatedAt,
                IsActive = plan.IsActive
            };
        }
    }
}
