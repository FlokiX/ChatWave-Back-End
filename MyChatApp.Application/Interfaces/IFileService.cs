using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyChatApp.Application.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveUserAvatarAsync(IFormFile file);
        Task DeleteFileAsync(string relativePath);
        Task<string> SaveFileAsync(IFormFile file, string subfolder);
        bool FileExists(string relativePath);
    }

}
