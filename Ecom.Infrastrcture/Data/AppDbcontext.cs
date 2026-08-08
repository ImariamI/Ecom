using Microsoft.EntityFrameworkCore;
using Ecom.Core.Entities.Product;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Data
{
    public class AppDbcontext : DbContext

    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }

        public virtual DbSet<Category> Categories{get;set;}
        public virtual DbSet<Product> Products{get;set;}
        public virtual DbSet<Photo> Photos{get;set;}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
