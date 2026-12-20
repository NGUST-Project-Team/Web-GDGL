namespace Web_GDGL.Models;

/// <summary>
/// 資料夾路徑設定 使用者敏感資料皆放在 Root 下
/// </summary>
public class DataPaths(string root)
{
    public string Root { get; } = root;
    public string Avatar => Path.Combine(Root, "avatar");
    public string Keys => Path.Combine(Root, "keys");
}
