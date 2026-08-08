using Ecom.Core.Interfaces;
using Ecom.infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbcontext _Context;
        public IcategoryRepositry categoryRepositry {  get;  }

        public IphotoRepositry photoRepositry { get; }

        public IproductRepositry productRepositry { get; }
        public UnitOfWork(AppDbcontext dbcontext)
        {
            _Context = dbcontext;
            categoryRepositry = new CategoryRepositry(dbcontext);
            photoRepositry = new PhotoRepositry(dbcontext);
            productRepositry = new ProductRepositry(dbcontext);



        }
    }
}
