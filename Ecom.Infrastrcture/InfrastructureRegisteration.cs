using Ecom.Core.Entities;
using Ecom.Core.Interfaces;
using Ecom.infrastructure.Data;
using Ecom.infrastructure.Repositries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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

            services.AddDbContext<AppDbcontext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("EcomDataBase"));
            });
            return services;
        }
    }
}
