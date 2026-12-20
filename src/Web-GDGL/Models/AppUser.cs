using Microsoft.AspNetCore.Identity;

namespace Web_GDGL.Models;

/// <summary>
/// 使用者 對應 AspNetUsers 資料表
/// </summary>
public class AppUser : IdentityUser
{
    /// <summary>資料建立時之 UTC 時間</summary>
    public DateTime CreatedAt { get; set; }
}
