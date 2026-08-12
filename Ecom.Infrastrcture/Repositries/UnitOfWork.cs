using AutoMapper;
using Ecom.Core.Interfaces;
using Ecom.Core.Servieces;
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
        private readonly IMapper mapper;
        private readonly IImageMangementService imageMangementService;
        public IcategoryRepositry categoryRepositry {  get;  }

        public IphotoRepositry photoRepositry { get; }

        public IproductRepositry productRepositry { get; }
        public UnitOfWork(AppDbcontext dbcontext, IMapper mapper, IImageMangementService imageMangementService)
        {
            _Context = dbcontext;
            this.mapper = mapper;
            this.imageMangementService = imageMangementService;
            categoryRepositry = new CategoryRepositry(dbcontext);
            photoRepositry = new PhotoRepositry(dbcontext);
            productRepositry = new ProductRepositry(dbcontext, mapper, imageMangementService);
       
        }
    }
}
