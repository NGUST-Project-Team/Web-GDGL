using System.Globalization;

namespace Web_GDGL.Models;

/// <summary>
/// 將資料庫中的 UTC 時間轉換為顯示用之時區
/// </summary>
public static class TimeFormat
{
    public static TimeZoneInfo Zone { get; private set; } = TimeZoneInfo.Utc;

    public static void Configure(string? timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
            return;
        try
        {
            Zone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (Exception e) when (e is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            Zone = TimeZoneInfo.Utc;
        }
    }

    public static string Format(DateTime utc)
    {
        var value = utc.Kind == DateTimeKind.Utc ? utc : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(value, Zone).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }
}
