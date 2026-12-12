using BookingApi.Domain.Enums;

namespace BookingApi.Domain.Filters;

public class PageQuery
{
    public int Page{get;set;} = 1;
    public int PageSize{get;set;} = 10;
}

public class CategoryFilter : PageQuery
{
    public string? Search{get;set;}
}

public class ResourceFilter : PageQuery
{
    public Guid? CategoryId{get;set;}
    public string? Search{get;set;}
    public int? MinCapacity{get;set;}
    public bool? IsActive{get;set;}
}

public class BookingFilter : PageQuery
{
    public Guid? ResourceId{get;set;}
    public Guid? UserId{get;set;}
    public BookingStatus? Status{get;set;}
    public DateTime? From{get;set;}
    public DateTime? To{get;set;}
    public string? Search{get;set;}
}
