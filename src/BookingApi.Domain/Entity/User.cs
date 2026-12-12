namespace BookingApi.Domain.Entity;

public class User
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public string Email{get;set;} = null!;
    public string PasswordHash{get;set;} = null!;
    public string FullName{get;set;} = null!;
    public bool IsEmailConfirmed{get;set;}
    public string? EmailConfirmationToken{get;set;}
    public DateTime CreatedAt{get;set;} = DateTime.UtcNow;

    public Guid RoleId{get;set;}
    public Role Role{get;set;} = null!;
    public List<Booking> Bookings{get;set;} = [];
}
