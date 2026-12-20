namespace Web_GDGL.Models;

/// <summary>
/// 權限等級 (Identity Role 名稱)
/// </summary>
public static class Roles
{
    public const string Owner = "owner";
    public const string Admin = "admin";
    public const string User = "user";

    /// <summary>由高階到低階排列之所有權限等級</summary>
    public static readonly string[] All = [Owner, Admin, User];

    public static bool IsValid(string? role) => role is not null && All.Contains(role);
}

/// <summary>
/// 授權原則名稱 高權限者同樣符合低權限之原則
/// </summary>
public static class Policies
{
    public const string User = "RequireUser";
    public const string Admin = "RequireAdmin";
    public const string Owner = "RequireOwner";
}
