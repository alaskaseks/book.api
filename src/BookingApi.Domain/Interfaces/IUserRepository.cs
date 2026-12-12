using BookingApi.Domain.Entity;

namespace BookingApi.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByConfirmationTokenAsync(string token);
    Task<Role> GetRoleAsync(string name);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
