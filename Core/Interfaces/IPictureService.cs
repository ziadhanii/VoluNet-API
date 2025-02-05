namespace Core.Interfaces;

public interface IPictureService
{
    Task<string> SavePicture(IFormFile poster);

    Task<string?> UpdatePictureAsync(IFormFile? newPicture, string? oldPictureName);

    Task<bool> DeletePictureAsync(string? pictureName);
}