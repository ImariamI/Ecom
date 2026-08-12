using Ecom.Core.Servieces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries.Service
{
    public class ImageMangementService : IImageMangementService
    {
        private readonly IFileProvider fileProvider;
        public ImageMangementService(IFileProvider fileProvider)
        {
            this.fileProvider = fileProvider;
        }
        public async Task<List<string>> AddImagesAsync(IFormFileCollection files, string src)
        {
            var SaveImageSrc = new List<string>();
            var ImageDirectory = Path.Combine("wwwroot", "Images", src);
            if (Directory.Exists(ImageDirectory) == false)
            {
                Directory.CreateDirectory(ImageDirectory);
            }
            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var ImageName = file.FileName;
                    var ImageSrc = $"/Images/{src}/{ImageName}";
                    var root = Path.Combine(ImageDirectory, file.FileName);
                    using (var stream = new FileStream(root, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    SaveImageSrc.Add(ImageSrc);
                }
            }
            return SaveImageSrc;
        }

        public void DeleteImageAsync(string src)
        {
           var info = fileProvider.GetFileInfo(src);
            if (info.Exists)
            {
                File.Delete(info.PhysicalPath);
            }
           
        }
    }
}
