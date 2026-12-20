using Microsoft.EntityFrameworkCore;
using Web_GDGL.Data;
using Web_GDGL.Models;

namespace Web_GDGL.Services;

public class AvatarService(AppDbContext db, DataPaths paths) : IAvatarService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public async Task<ServiceResult<AvatarFile>> GetFileAsync(string userId)
    {
        var avatar = await db.Avatars.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId);
        var fileName = avatar?.FileName;

        if (!IsSafeFileName(fileName))
            fileName = Avatar.DefaultFileName;

        var fullPath = Path.Combine(paths.Avatar, fileName!);
        if (!File.Exists(fullPath))
        {
            fileName = Avatar.DefaultFileName;
            fullPath = Path.Combine(paths.Avatar, fileName);
            if (!File.Exists(fullPath))
                return ServiceResult<AvatarFile>.Fail(ServiceResult.NotFound("找不到預設頭像檔案"));
        }

        return ServiceResult<AvatarFile>.Ok(new AvatarFile(fullPath, GetContentType(fileName!)));
    }

    public async Task<ServiceResult> UploadAsync(string userId, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return ServiceResult.BadRequest("請選擇要上傳的圖片檔案");

        if (file.Length > MaxFileSizeBytes)
            return ServiceResult.BadRequest("頭像檔案大小不可超過 5 MB");

        // 讀取檔案前 12 bytes 驗證真實圖片格式
        var header = new byte[12];
        await using (var stream = file.OpenReadStream())
        {
            var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
            if (read < 12)
                return ServiceResult.BadRequest("不支援的圖片格式 僅支援 JPEG、PNG、GIF、WebP");
        }

        var ext = DetectImageExtension(header);
        if (ext is null)
            return ServiceResult.BadRequest("不支援的圖片格式 僅支援 JPEG、PNG、GIF、WebP");

        Directory.CreateDirectory(paths.Avatar);
        var newFileName = $"{Guid.NewGuid():N}{ext}";
        var newFullPath = Path.Combine(paths.Avatar, newFileName);

        await using (var target = new FileStream(newFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(target);
        }

        string? oldFileName = null;
        var avatar = await db.Avatars.FirstOrDefaultAsync(a => a.UserId == userId);
        if (avatar is null)
        {
            db.Avatars.Add(new Avatar
            {
                UserId = userId,
                FileName = newFileName,
                CreatedAt = DateTime.UtcNow,
            });
        }
        else
        {
            oldFileName = avatar.FileName;
            avatar.FileName = newFileName;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            TryDeleteFile(newFileName);
            throw;
        }

        if (oldFileName is not null && !string.Equals(oldFileName, newFileName, StringComparison.Ordinal))
            TryDeleteFile(oldFileName);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(string userId)
    {
        var avatar = await db.Avatars.FirstOrDefaultAsync(a => a.UserId == userId);
        if (avatar is null)
        {
            db.Avatars.Add(new Avatar
            {
                UserId = userId,
                FileName = Avatar.DefaultFileName,
                CreatedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        var oldFileName = avatar.FileName;
        avatar.FileName = Avatar.DefaultFileName;
        await db.SaveChangesAsync();

        TryDeleteFile(oldFileName);
        return ServiceResult.Ok();
    }

    public async Task DeleteCustomFileOnDiskAsync(string userId)
    {
        var avatar = await db.Avatars.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId);
        if (avatar is not null)
            TryDeleteFile(avatar.FileName);
    }

    public async Task EnsureDefaultRecordAsync(string userId)
    {
        var exists = await db.Avatars.AsNoTracking().AnyAsync(a => a.UserId == userId);
        if (exists)
            return;

        db.Avatars.Add(new Avatar
        {
            UserId = userId,
            FileName = Avatar.DefaultFileName,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync();
    }

    private void TryDeleteFile(string? fileName)
    {
        if (!IsSafeFileName(fileName))
            return;

        // 預設頭像不可被刪除或覆寫
        if (string.Equals(fileName, Avatar.DefaultFileName, StringComparison.OrdinalIgnoreCase))
            return;

        var fullPath = Path.Combine(paths.Avatar, fileName!);
        if (File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
            }
            catch
            {
                // 檔案可能已被移除 忽略
            }
        }
    }

    private static bool IsSafeFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;
        if (fileName.Contains('/') || fileName.Contains('\\') || fileName.Contains(".."))
            return false;
        return true;
    }

    private static string? DetectImageExtension(byte[] h)
    {
        // JPEG: FF D8 FF
        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF)
            return ".jpeg";

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47
            && h[4] == 0x0D && h[5] == 0x0A && h[6] == 0x1A && h[7] == 0x0A)
            return ".png";

        // GIF: GIF87a / GIF89a
        if (h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38
            && (h[4] == 0x37 || h[4] == 0x39) && h[5] == 0x61)
            return ".gif";

        // WebP: RIFF....WEBP
        if (h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
            && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50)
            return ".webp";

        return null;
    }

    private static string GetContentType(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "image/jpeg",
        };
    }
}
