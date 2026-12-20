using Web_GDGL.Models;

namespace Web_GDGL.Services;

public interface IReportService
{
    Task<ServiceResult<List<ReportView>>> GetByTaskAsync(long taskId);
    Task<ServiceResult<ReportView>> CreateAsync(string userId, CreateReportRequest request);
}
