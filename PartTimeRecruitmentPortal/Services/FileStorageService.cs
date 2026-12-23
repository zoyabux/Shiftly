namespace PartTimeRecruitmentPortal.Services;

public class FileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly IWebHostEnvironment _environment;

    public FileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string?> SaveProfilePhotoAsync(IFormFile? file, string userId)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        if (file.Length > 2 * 1024 * 1024)
        {
            throw new InvalidOperationException("Profile photos must be 2 MB or smaller.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Use a JPG, PNG, or WEBP image.");
        }

        var folder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
        Directory.CreateDirectory(folder);
        var fileName = $"{userId}{extension}";
        var path = Path.Combine(folder, fileName);
        await using var stream = File.Create(path);
        await file.CopyToAsync(stream);
        return $"/uploads/profiles/{fileName}";
    }
}
