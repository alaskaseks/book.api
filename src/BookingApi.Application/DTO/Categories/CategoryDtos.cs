namespace BookingApi.Application.DTO.Categories;

public class CategoryRequest
{
    public string Name{get;set;} = string.Empty;
}

public class CategoryDto
{
    public Guid Id{get;set;}
    public string Name{get;set;} = string.Empty;
}
