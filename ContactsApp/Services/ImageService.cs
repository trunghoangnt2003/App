using Microsoft.Extensions.Logging;

namespace ContactsApp.Services;


public class ImageService : IImageService
{
    private readonly ILogger<ImageService>? _logger;
    private readonly string _imageDirectory;

    public ImageService(ILogger<ImageService>? logger = null)
    {
        _logger = logger;
        _imageDirectory = Path.Combine(FileSystem.AppDataDirectory, "ContactImages");
        if (!Directory.Exists(_imageDirectory))
        {
            Directory.CreateDirectory(_imageDirectory);
            _logger?.LogInformation("Created image directory: {Path}", _imageDirectory);
        }
    }


    public async Task<string?> PickAndSaveImageAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.Media>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Media>();
                if (status != PermissionStatus.Granted)
                {
                    _logger?.LogWarning("Media permission denied");
                    return null;
                }
            }
            
            var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Chọn ảnh đại diện"
            });

            if (result == null)
            {
                _logger?.LogInformation("User cancelled image picker");
                return null;
            }


            var fileName = $"contact_{Guid.NewGuid():N}.jpg";
            var destinationPath = Path.Combine(_imageDirectory, fileName);


            using var sourceStream = await result.OpenReadAsync();
            using var destinationStream = File.Create(destinationPath);
            await sourceStream.CopyToAsync(destinationStream);

            _logger?.LogInformation("Image saved to: {Path}", destinationPath);

            
            return fileName;
        }
        catch (PermissionException pex)
        {
            _logger?.LogError(pex, "Permission denied for media access");
            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error picking and saving image");
            return null;
        }
    }

    public async Task<bool> DeleteImageAsync(string imagePath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return false;

            var fullPath = GetImageFullPath(imagePath);
            
            if (File.Exists(fullPath))
            {
                await Task.Run(() => File.Delete(fullPath));
                _logger?.LogInformation("Deleted image: {Path}", fullPath);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error deleting image");
            return false;
        }
    }
    
    public string GetImageFullPath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return string.Empty;


        if (Path.IsPathRooted(relativePath))
            return relativePath;


        return Path.Combine(_imageDirectory, relativePath);
    }
}

