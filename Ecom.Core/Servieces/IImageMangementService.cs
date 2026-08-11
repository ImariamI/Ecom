using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Servieces
{
    public interface IImageMangementService
    {
        Task<List<string>> AddImagesAsync(IFormFileCollection files,string src);
        Task DeleteImageAsync(string src);
    }
}
