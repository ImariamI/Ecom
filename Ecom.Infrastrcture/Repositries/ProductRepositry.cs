using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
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
    public class ProductRepositry : GenericRepositries<Product>, IproductRepositry
    {
        private readonly AppDbcontext _context;
        private readonly IMapper mapper;
        private readonly IImageMangementService imageMangementService;
        public ProductRepositry(AppDbcontext context, IMapper mapper, IImageMangementService imageMangementService) : base(context)
        {
            this.mapper = mapper;
            this._context = context;
            this.imageMangementService = imageMangementService;
        }

        public async Task<bool> AddAsync(AddProductDTO productDTO)
        {
            if (productDTO == null)
            {
               return false;
            }
            var product = mapper.Map<Product>(productDTO);
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            var ImagePath = await imageMangementService.AddImagesAsync(productDTO.Photo, productDTO.Name);
            var photo = ImagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductID = product.Id,

            }).ToList();
            await _context.Photos.AddRangeAsync(photo);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
