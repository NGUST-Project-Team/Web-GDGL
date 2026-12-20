using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Web_GDGL.Services;

namespace Web_GDGL.Controllers.API;

[ApiController]
[AutoValidateAntiforgeryToken]
public abstract class ApiControllerBase : ControllerBase
{
    protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

    protected IActionResult ToActionResult(ServiceResult result)
    {
        return result.Status switch
        {
            ResultStatus.Ok => Ok(new { message = result.Message ?? "操作成功" }),
            ResultStatus.BadRequest => BadRequest(new { message = result.Message }),
            ResultStatus.Unauthorized => Unauthorized(new { message = result.Message }),
            ResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, new { message = result.Message }),
            ResultStatus.NotFound => NotFound(new { message = result.Message }),
            ResultStatus.Conflict => Conflict(new { message = result.Message }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = result.Message ?? "伺服器錯誤" }),
        };
    }

    protected IActionResult ToActionResult<T>(ServiceResult<T> result)
    {
        return result.Status == ResultStatus.Ok
            ? Ok(result.Data)
            : ToActionResult((ServiceResult)result);
    }
}
