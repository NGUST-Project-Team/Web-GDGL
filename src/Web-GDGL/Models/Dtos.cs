using System.ComponentModel.DataAnnotations;

namespace Web_GDGL.Models;

// ===== 頁面與 API 共用之資料檢視 =====

/// <summary>使用者摘要</summary>
public record UserSummary(string Id, string UserName, string Role, bool Locked, DateTime CreatedAt);

/// <summary>回報內容與作者名稱</summary>
public record ReportView(long Id, long TaskId, string UserId, string UserName, string Content, DateTime CreatedAt);

/// <summary>任務指派彙整</summary>
public record TaskAssignmentSummary(HashSet<long> AssignedTaskIds, HashSet<long> MyAssignedTaskIds);

// ===== API 請求內容 =====

public class LoginRequest
{
    [Required(ErrorMessage = "請輸入名稱")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "請輸入密碼")]
    public string Password { get; set; } = "";
}

public class CreateTaskRequest
{
    [Required(ErrorMessage = "請輸入標題")]
    [StringLength(200, ErrorMessage = "標題不可超過 200 字")]
    public string Title { get; set; } = "";

    public string? Description { get; set; }
}

public class SetTaskCompleteRequest
{
    public long Id { get; set; }
    public bool Complete { get; set; }
}

public class UpdateTaskRequest
{
    public long Id { get; set; }

    [StringLength(200, ErrorMessage = "標題不可超過 200 字")]
    public string? Title { get; set; }

    public string? Description { get; set; }
}

public class AssignRequest
{
    public long TaskId { get; set; }

    [Required(ErrorMessage = "請選擇使用者")]
    public string UserId { get; set; } = "";
}

public class CreateReportRequest
{
    public long TaskId { get; set; }

    [Required(ErrorMessage = "請輸入回報內容")]
    [StringLength(10000, ErrorMessage = "回報內容不可超過 10000 字")]
    public string Content { get; set; } = "";
}

public class ChangeNameRequest
{
    [Required(ErrorMessage = "請輸入名稱")]
    [StringLength(64, ErrorMessage = "名稱不可超過 64 字")]
    public string UserName { get; set; } = "";
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "請輸入目前密碼")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "請輸入新密碼")]
    public string NewPassword { get; set; } = "";

    public string? ConfirmPassword { get; set; }
}

public class CreateUserRequest
{
    [Required(ErrorMessage = "請輸入名稱")]
    [StringLength(64, ErrorMessage = "名稱不可超過 64 字")]
    public string UserName { get; set; } = "";

    [Required(ErrorMessage = "請輸入密碼")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "請選擇權限等級")]
    public string Role { get; set; } = "";
}

public class ResetPasswordRequest
{
    [Required(ErrorMessage = "請指定使用者")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "請輸入新密碼")]
    public string NewPassword { get; set; } = "";
}

public class SetRoleRequest
{
    [Required(ErrorMessage = "請指定使用者")]
    public string Id { get; set; } = "";

    [Required(ErrorMessage = "請選擇權限等級")]
    public string Role { get; set; } = "";
}

public class SetLockRequest
{
    [Required(ErrorMessage = "請指定使用者")]
    public string Id { get; set; } = "";

    public bool Locked { get; set; }
}

public class CreateCalendarEventRequest
{
    [Required(ErrorMessage = "請選擇日期")]
    public string EventDate { get; set; } = "";

    [Required(ErrorMessage = "請輸入行程標題")]
    [StringLength(200, ErrorMessage = "行程標題不可超過 200 字")]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "行程說明不可超過 2000 字")]
    public string? Description { get; set; }
}

public class UpdateCalendarEventRequest
{
    public long Id { get; set; }

    [Required(ErrorMessage = "請選擇日期")]
    public string EventDate { get; set; } = "";

    [Required(ErrorMessage = "請輸入行程標題")]
    [StringLength(200, ErrorMessage = "行程標題不可超過 200 字")]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "行程說明不可超過 2000 字")]
    public string? Description { get; set; }
}
