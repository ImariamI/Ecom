using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using Ecom.Core.Interfaces;
using Ecom.Core.Servieces;
using Ecom.Core.Sharing;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

        public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync(ProuductParams prouductParams)
        {
            var query = _context.Products.Include(p => p.category).Include(p => p.photos)
                .AsNoTracking();
            // Filtering by Word
            if(!string.IsNullOrEmpty(prouductParams.Search))
            {
                var searchWord = prouductParams.Search.Split(' ');
                query = query.Where(p => searchWord.All(word =>
                p.Name.ToLower().Contains(word.ToLower()) || p.Description.ToLower().Contains(word.ToLower())));
            }

            if (prouductParams.CategoryID.HasValue) query = query.Where(m => m.CategoryId == prouductParams.CategoryID);
            if (!string.IsNullOrEmpty(prouductParams.Sort))
            {
                query = prouductParams.Sort switch
                {
                    "priceAce" => query.OrderBy(p => p.NewPrice),
                    "priceDce" => query.OrderByDescending(p => p.NewPrice),
                    "category" => query.OrderBy(p => p.category.Name),
                    _ => query.OrderBy(p => p.Name),
                };
            }
            prouductParams.PageNumber = prouductParams.PageNumber < 1 ? 1 : prouductParams.PageNumber;
            prouductParams.PageSize = prouductParams.PageSize < 1 ? 3 : prouductParams.PageSize;
            query = query.Skip(prouductParams.PageSize * (prouductParams.PageNumber - 1)).Take(prouductParams.PageSize);
           var result = mapper.Map<List<ProductDTO>>( query);
            return result;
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

        public Task DeleteAsync(Product product)
        {
           
            
                var FindPhoto = _context.Photos.Where(p => p.ProductID == product.Id).ToList();
                foreach (var photo in FindPhoto)
                {
                    imageMangementService.DeleteImageAsync(photo.ImageName);
                }
       
                _context.Products.Remove(product);
                _context.SaveChanges();
            
            return Task.CompletedTask;
        }

        public async Task<bool> UpdateAsync(UpdateProductDTO updateProductDTO)
        {
          if(updateProductDTO == null)
            {
                return false;
            }
          var FindProduct = await _context.Products.Include(m=>m.category).Include(m=>m.photos).FirstOrDefaultAsync(p => p.Id == updateProductDTO.Id);
            if(FindProduct == null)
                {
                    return false;
                }
              mapper.Map(updateProductDTO, FindProduct);
            var FindPhoto = await _context.Photos.Where(p => p.ProductID == updateProductDTO.Id).ToListAsync();
            foreach(var photo in FindPhoto)
            {
            imageMangementService.DeleteImageAsync(photo.ImageName);
            }
            _context.Photos.RemoveRange(FindPhoto);
            var ImagePath = await imageMangementService.AddImagesAsync(updateProductDTO.Photo, updateProductDTO.Name);
            var photoList = ImagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductID = FindProduct.Id,
            }).ToList();
            _context.Photos.AddRange(photoList);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
