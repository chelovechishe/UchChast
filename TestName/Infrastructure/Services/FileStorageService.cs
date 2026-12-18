using Amazon.S3;
using Amazon.S3.Model;
using Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IAmazonS3? _s3;
        private readonly string? _bucketName;

        public FileStorageService(IWebHostEnvironment environment, IConfiguration config, IAmazonS3? s3 = null)
        {
            _environment = environment;
            _s3 = s3;
            _bucketName = config["S3:BucketName"];
        }

        public async Task<string> SaveFileAsync(IFormFile file, long studentId, string documentType)
        {
            if (file == null || file.Length == 0) return string.Empty;

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{documentType}_{Guid.NewGuid():N}{extension}";
            var key = $"uploads/{studentId}/{fileName}";

            // Если настроен S3 — грузим в облако
            if (_s3 != null && !string.IsNullOrEmpty(_bucketName))
            {
                using var stream = file.OpenReadStream();
                await _s3.PutObjectAsync(new PutObjectRequest
                {
                    BucketName = _bucketName,
                    Key = key,
                    InputStream = stream,
                    ContentType = file.ContentType
                });
                return $"https://{_bucketName}.storage.yandexcloud.net/{key}";
            }

            // Иначе — локально (с fallback для .exe)
            var webRoot = _environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
            var uploadsFolder = Path.Combine(webRoot, "uploads", studentId.ToString());
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"uploads/{studentId}/{fileName}";
        }

        public void DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;

            if (filePath.StartsWith("http") && _s3 != null && !string.IsNullOrEmpty(_bucketName))
            {
                var key = filePath.Substring(filePath.IndexOf(".net/") + 5);
                _s3.DeleteObjectAsync(_bucketName, key).Wait();
                return;
            }

            var webRoot = _environment.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot");
            var fullPath = Path.Combine(webRoot, filePath);
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
    }
}