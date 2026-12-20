using Microsoft.AspNetCore.Identity;

namespace Web_GDGL.Services;

public enum ResultStatus
{
    Ok,
    BadRequest,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict,
}

/// <summary>
/// Service 執行結果 由 API Controller 轉換為對應之 HTTP 狀態碼
/// </summary>
public record ServiceResult(ResultStatus Status, string? Message = null)
{
    public bool Succeeded => Status == ResultStatus.Ok;

    public static ServiceResult Ok(string? message = null) => new(ResultStatus.Ok, message);
    public static ServiceResult BadRequest(string message) => new(ResultStatus.BadRequest, message);
    public static ServiceResult Unauthorized(string message) => new(ResultStatus.Unauthorized, message);
    public static ServiceResult Forbidden(string message) => new(ResultStatus.Forbidden, message);
    public static ServiceResult NotFound(string message) => new(ResultStatus.NotFound, message);
    public static ServiceResult Conflict(string message) => new(ResultStatus.Conflict, message);

    /// <summary>將 Identity 的錯誤轉換為結果 名稱重複時為 Conflict</summary>
    public static ServiceResult FromIdentity(IdentityResult result)
    {
        if (result.Succeeded)
            return Ok();
        var message = string.Join(" ", result.Errors.Select(e => e.Description));
        return result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            ? Conflict(message)
            : BadRequest(message);
    }
}

/// <summary>
/// 帶有資料的 Service 執行結果
/// </summary>
public record ServiceResult<T>(ResultStatus Status, T? Data = default, string? Message = null)
    : ServiceResult(Status, Message)
{
    public static ServiceResult<T> Ok(T data) => new(ResultStatus.Ok, data);
    public static ServiceResult<T> Fail(ServiceResult result) => new(result.Status, default, result.Message);
}
