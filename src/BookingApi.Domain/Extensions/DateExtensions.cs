namespace BookingApi.Domain.Extensions;

public static class DateExtensions
{
    public static DateTime ToUtc(this DateTime date)
    {
        return date.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(date, DateTimeKind.Utc)
            : date.ToUniversalTime();
    }
}
