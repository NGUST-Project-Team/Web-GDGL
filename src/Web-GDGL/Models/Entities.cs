namespace Web_GDGL.Models;

/// <summary>
/// 任務 對應 tasks 資料表
/// </summary>
public class TaskItem
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    /// <summary>是否已關閉</summary>
    public bool Complete { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 任務指派 對應 assign 資料表
/// </summary>
public class TaskAssignment
{
    public long TaskId { get; set; }
    public string UserId { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 任務回報 對應 reports 資料表
/// </summary>
public class Report
{
    public long Id { get; set; }
    public long TaskId { get; set; }
    public string UserId { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 使用者頭像 對應 avatars 資料表 只記錄檔名
/// </summary>
public class Avatar
{
    public const string DefaultFileName = "default.jpeg";

    public string UserId { get; set; } = "";
    public string FileName { get; set; } = DefaultFileName;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 行事曆行程 對應 calendar_events 資料表
/// </summary>
public class CalendarEvent
{
    public long Id { get; set; }
    public DateOnly EventDate { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
