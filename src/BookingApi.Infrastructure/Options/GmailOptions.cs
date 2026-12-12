namespace BookingApi.Infrastructure.Options;

public class GmailOptions
{
    public const string SectionName = "Gmail";

    public string Host{get;set;} = string.Empty;
    public int Port{get;set;} = 587;
    public string SenderEmail{get;set;} = string.Empty;
    public string Password{get;set;} = string.Empty;
}
