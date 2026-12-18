using Core.Settings;

namespace Infrastructure.Services;

public class PictureService : IPictureService
{
    private readonly string _imagesPath;

    public PictureService(IWebHostEnvironment webHostEnvironment)
    {
        _imagesPath = Path.Combine(webHostEnvironment.WebRootPath, FileSettings.ImagesPath.TrimStart('/'));
        Directory.CreateDirectory(_imagesPath);
    }

    public async Task<string> SavePicture(IFormFile picture)
    {
        var pictureName = $"{Guid.NewGuid()}{Path.GetExtension(picture.FileName)}";

        var path = Path.Combine(_imagesPath, pictureName);

        await using var stream = File.Create(path);
        await picture.CopyToAsync(stream);
        return pictureName;
    }


    public async Task<string?> UpdatePictureAsync(IFormFile? newPicture, string? oldPictureName)
    {
        if (newPicture is not null)
        {
            var newPictureName = await SavePicture(newPicture);

            if (!string.IsNullOrEmpty(oldPictureName))
            {
                var oldPicturePath = Path.Combine(_imagesPath, oldPictureName);
                if (File.Exists(oldPicturePath))
                {
                    File.Delete(oldPicturePath);
                }
            }

            return newPictureName;
        }

        return oldPictureName;
    }
    
    
    public async Task<bool> DeletePictureAsync(string? pictureName)
    {
        if (string.IsNullOrEmpty(pictureName))
            return false;

        var picturePath = Path.Combine(_imagesPath, pictureName);
    
        if (File.Exists(picturePath))
        {
            File.Delete(picturePath);
            return true;
        }

        return false;
    }

}