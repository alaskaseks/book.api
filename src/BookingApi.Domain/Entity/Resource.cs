namespace BookingApi.Domain.Entity;

public class Resource
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public string Name{get;set;} = null!;
    public string? Description{get;set;}
    public int Capacity{get;set;}
    public bool IsActive{get;set;} = true;

    public Guid CategoryId{get;set;}
    public ResourceCategory Category{get;set;} = null!;
    public List<Booking> Bookings{get;set;} = [];
}
