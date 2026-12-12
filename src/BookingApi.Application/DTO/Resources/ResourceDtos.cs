namespace BookingApi.Application.DTO.Resources;

public class ResourceRequest
{
    public string Name{get;set;} = string.Empty;
    public string? Description{get;set;}
    public int Capacity{get;set;}
    public bool IsActive{get;set;} = true;
    public Guid CategoryId{get;set;}
}

public class ResourceDto
{
    public Guid Id{get;set;}
    public string Name{get;set;} = string.Empty;
    public string? Description{get;set;}
    public int Capacity{get;set;}
    public bool IsActive{get;set;}
    public Guid CategoryId{get;set;}
    public string CategoryName{get;set;} = string.Empty;
}
