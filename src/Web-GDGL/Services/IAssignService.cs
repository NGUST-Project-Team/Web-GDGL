using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface IAssignService
{
    Task<ServiceResult<List<UserSummary>>> GetAssigneesAsync(long taskId);
    Task<TaskAssignmentSummary> GetAssignmentSummaryAsync(string currentUserId);
    Task<bool> IsAssignedAsync(long taskId, string userId);
    Task<ServiceResult> AssignAsync(AssignRequest request);
    Task<ServiceResult> UnassignAsync(long taskId, string userId);
}
