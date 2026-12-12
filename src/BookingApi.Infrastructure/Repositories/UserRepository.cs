using Microsoft.EntityFrameworkCore;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Interfaces;
using BookingApi.Infrastructure.Data;

namespace BookingApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DataContext _dataContext;

    public UserRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public Task<User?> GetByIdAsync(Guid id)
    {
        return _dataContext.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _dataContext.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
    }

    public Task<User?> GetByConfirmationTokenAsync(string token)
    {
        return _dataContext.Users.FirstOrDefaultAsync(u => u.EmailConfirmationToken == token);
    }

    public Task<Role> GetRoleAsync(string name)
    {
        return _dataContext.Roles.FirstAsync(r => r.Name == name);
    }

    public async Task AddAsync(User user)
    {
        await _dataContext.Users.AddAsync(user);
    }

    public Task SaveChangesAsync()
    {
        return _dataContext.SaveChangesAsync();
    }
}
