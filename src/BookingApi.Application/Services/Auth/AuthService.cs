using System.Net;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using BookingApi.Application.DTO.Auth;
using BookingApi.Application.Options;
using BookingApi.Application.Services.Email;
using BookingApi.Application.Services.Hash;
using BookingApi.Application.Services.Token;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Exceptions;
using BookingApi.Domain.Interfaces;

namespace BookingApi.Application.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly AppOptions _appOptions;

    public AuthService(IUserRepository userRepository, IPasswordService passwordService, ITokenService tokenService, IEmailService emailService, IOptions<AppOptions> appOptions)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _emailService = emailService;
        _appOptions = appOptions.Value;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.ToLowerInvariant();
        if (await _userRepository.GetByEmailAsync(email) != null)
        {
            throw new ConflictException("User with this email already exists.");
        }

        var role = await _userRepository.GetRoleAsync(RoleNames.User);
        var user = new User
        {
            Email = email,
            FullName = request.FullName,
            RoleId = role.Id,
            EmailConfirmationToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
        };
        user.PasswordHash = _passwordService.Hash(request.Password);

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var link = $"{_appOptions.BaseUrl}/api/auth/confirm-email?token={user.EmailConfirmationToken}";
        await _emailService.SendEmailAsync(
            user.Email,
            "Confirm your email",
            $"<p>Hi, {WebUtility.HtmlEncode(user.FullName)}!</p><p><a href=\"{link}\">Confirm email</a></p>");
    }

    public async Task ConfirmEmailAsync(string token)
    {
        var user = await _userRepository.GetByConfirmationTokenAsync(token)
            ?? throw new NotFoundException("Invalid or expired confirmation token.");
        user.IsEmailConfirmed = true;
        user.EmailConfirmationToken = null;
        await _userRepository.SaveChangesAsync();
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.ToLowerInvariant());
        if (user == null || !_passwordService.Verify(user.PasswordHash, request.Password))
        {
            throw new AuthenticationFailedException("Invalid email or password.");
        }
        if (!user.IsEmailConfirmed)
        {
            throw new ForbiddenException("Email is not confirmed.");
        }

        var (token, expiresAt) = _tokenService.Create(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            Email = user.Email,
            Role = user.Role.Name
        };
    }
}
