using BookingApi.Domain.Enums;

namespace BookingApi.Domain.Entity;

public class Booking
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public DateTime StartTime{get;set;}
    public DateTime EndTime{get;set;}
    public BookingStatus Status{get;set;} = BookingStatus.Confirmed;
    public string? Comment{get;set;}
    public DateTime CreatedAt{get;set;} = DateTime.UtcNow;

    public Guid ResourceId{get;set;}
    public Resource Resource{get;set;} = null!;
    public Guid UserId{get;set;}
    public User User{get;set;} = null!;
}
