using BookingApi.Domain.Entity;

namespace BookingApi.Application.Services.Token;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) Create(User user);
}
