namespace Web_GDGL.Models;

/// <summary>
/// 資料夾路徑設定 使用者敏感資料皆放在 Root 下
/// </summary>
public class DataPaths(string root)
{
    public string Avatar { get; } = Path.Combine(root, "avatar");
    public string Keys { get; } = Path.Combine(root, "keys");
}
