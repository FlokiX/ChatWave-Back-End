
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using MyChatApp.Application.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MyChatApp.API.Service
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private const string BaseUploadsFolder = "uploads";

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveUserAvatarAsync(IFormFile file)
        {
            return await SaveFileAsync(file, "avatars");
        }

        public async Task<string> SaveFileAsync(IFormFile file, string subfolder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл не может быть пустым");

            ValidateFileExtension(file);

            var uploadsFolder = Path.Combine(_env.WebRootPath, BaseUploadsFolder, subfolder);
            EnsureDirectoryExists(uploadsFolder);

            var fileName = GenerateUniqueFileName(file);
            var filePath = Path.Combine(uploadsFolder, fileName);

            await SaveFileToDisk(file, filePath);

            return $"/{BaseUploadsFolder}/{subfolder}/{fileName}";
        }

        public async Task DeleteFileAsync(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                throw new ArgumentException("Неверный путь к файлу");

            var absolutePath = GetAbsolutePath(relativePath);

            if (File.Exists(absolutePath))
            {
                await Task.Run(() => File.Delete(absolutePath));
            }
        }

        public bool FileExists(string relativePath)
        {
            return File.Exists(GetAbsolutePath(relativePath));
        }

        #region Private Helpers
        private string GetAbsolutePath(string relativePath)
        {
            return Path.Combine(
                _env.WebRootPath,
                relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
            );
        }

        private void ValidateFileExtension(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (Array.IndexOf(allowedExtensions, extension) == -1)
                throw new ArgumentException("Недопустимый формат файла");
        }

        private void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
        }

        private string GenerateUniqueFileName(IFormFile file)
        {
            return $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        }

        private async Task SaveFileToDisk(IFormFile file, string filePath)
        {
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
        }
        #endregion
    }
}