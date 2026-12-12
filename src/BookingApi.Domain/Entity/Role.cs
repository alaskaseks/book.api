namespace BookingApi.Domain.Entity;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public class Role
{
    public Guid Id{get;set;} = Guid.NewGuid();
    public string Name{get;set;} = null!;
    public List<User> Users{get;set;} = [];
}
