using DocumentService.Application.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentService.Infrastructure.Service
{
    public class FileService : IFileService
    {
        IWebHostEnvironment env;

        public FileService(IWebHostEnvironment env)
        {
            this.env = env;
        }



        public async Task<string> UploadFile(IFormFile file, string folderName)
        {
            string rootPath = env.WebRootPath;

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

            string folderPath = Path.Combine(rootPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(folderName, fileName);
        }
    }
}
