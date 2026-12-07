using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        private readonly IWebHostEnvironment env;
        private readonly ILogger<AttachmentService> logger;

        public AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger)
        {
            this.env = env;
            this.logger = logger;
        }

        public async Task<string?> UploadAsync(Stream stream, string fileName, string folder, CancellationToken ct = default)
        {
            if (stream == null || !stream.CanRead || (stream.CanSeek && stream.Length == 0))
            {
                logger.LogWarning("Upload rejected: the file is empty or unreadable.");
                return null;
            }

            if (stream.CanSeek && stream.Length > MaxFileSize)
            {
                logger.LogWarning("Upload rejected: the file is bigger than 5 MB.");
                return null;
            }

            var extension = Path.GetExtension(fileName ?? "").ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                logger.LogWarning("Upload rejected: the extension {Extension} is not allowed.", extension);
                return null;
            }

            try
            {
                var folderPath = GetFolderPath(folder);
                Directory.CreateDirectory(folderPath);

                var newName = $"{Guid.NewGuid():N}{extension}";

                var fullPath = Path.Combine(folderPath, newName);
                await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
                await stream.CopyToAsync(fileStream, ct);

                return newName;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Upload failed while saving the file.");
                return null;
            }
        }

        public bool Delete(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
            {
                return false;
            }

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folder), Path.GetFileName(fileName));
                if (!File.Exists(fullPath))
                {
                    return false;
                }

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Delete failed for {FileName}.", fileName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
            {
                return null;
            }

            var fullPath = Path.Combine(GetFolderPath(folder), Path.GetFileName(fileName));
            if (!File.Exists(fullPath))
            {
                return null;
            }

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }

        private string GetFolderPath(string folder)
        {
            return Path.Combine(env.ContentRootPath, "Uploads", folder);
        }
    }
}
