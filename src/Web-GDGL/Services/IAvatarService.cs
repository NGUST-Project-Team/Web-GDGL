using Microsoft.AspNetCore.Http;

namespace Web_GDGL.Services;

public record AvatarFile(string FullPath, string ContentType);

public interface IAvatarService
{
    Task<ServiceResult<AvatarFile>> GetFileAsync(string userId);
    Task<ServiceResult> UploadAsync(string userId, IFormFile file);
    Task<ServiceResult> DeleteAsync(string userId);
    Task DeleteCustomFileOnDiskAsync(string userId);
    Task EnsureDefaultRecordAsync(string userId);
}
