namespace BookingApi.Domain.Entity;

public class ResourceCategory
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public string Name{get;set;} = null!;
    public List<Resource> Resources{get;set;} = [];
}
