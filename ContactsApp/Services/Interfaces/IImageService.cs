namespace ContactsApp.Services;

/// <summary>
/// IImageService - Interface cho image operations
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Pick ảnh từ gallery và lưu local
    /// </summary>
    /// <returns>Đường dẫn local file hoặc null nếu cancel</returns>
    Task<string?> PickAndSaveImageAsync();

    /// <summary>
    /// Xóa ảnh local
    /// </summary>
    Task<bool> DeleteImageAsync(string imagePath);

    /// <summary>
    /// Lấy full path từ relative path
    /// </summary>
    string GetImageFullPath(string relativePath);
}

