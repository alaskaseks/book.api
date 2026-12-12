namespace BookingApi.Application.DTO.Bookings;

public class CreateBookingRequest
{
    public Guid ResourceId{get;set;}
    public DateTime StartTime{get;set;}
    public DateTime EndTime{get;set;}
    public string? Comment{get;set;}
}

public class BookingDto
{
    public Guid Id{get;set;}
    public Guid ResourceId{get;set;}
    public string ResourceName{get;set;} = string.Empty;
    public Guid UserId{get;set;}
    public string UserEmail{get;set;} = string.Empty;
    public DateTime StartTime{get;set;}
    public DateTime EndTime{get;set;}
    public string Status{get;set;} = string.Empty;
    public string? Comment{get;set;}
    public DateTime CreatedAt{get;set;}
}
