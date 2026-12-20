using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface ITaskService
{
    Task<List<TaskItem>> ListAsync();
    Task<ServiceResult<TaskItem>> GetAsync(long id);
    Task<ServiceResult<TaskItem>> CreateAsync(CreateTaskRequest request);
    Task<ServiceResult<TaskItem>> SetCompleteAsync(SetTaskCompleteRequest request);
    Task<ServiceResult<TaskItem>> UpdateAsync(UpdateTaskRequest request);
    Task<ServiceResult> DeleteAsync(long id);
}
