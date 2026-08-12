using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.Core.Servieces;
using Ecom.infrastructure.Data;
using Ecom.infrastructure.Repositries;
using Ecom.infrastructure.Repositries.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure
{
    public static class InfrastructureRegisteration
    {
        public static IServiceCollection InfrastructureConfigration(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepositry<>), typeof(GenericRepositries<>));
            
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<IImageMangementService, ImageMangementService>();
           services.AddSingleton<IFileProvider>(new PhysicalFileProvider(
    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")
));
            services.AddDbContext<AppDbcontext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("EcomDataBase"));
            });
            return services;
        }
    }
}
