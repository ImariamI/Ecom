using AutoMapper;
using Ecom.API.Helper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using Ecom.Core.Interfaces;
using Ecom.Core.Sharing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Ecom.API.Controllers
{
   
    public class ProductController : BaseController
    {
        public ProductController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }
        [HttpGet("get-all")]
        public async Task<IActionResult>get([FromQuery] ProuductParams prouductParams)
        {
            try
            {
                // Task<IEnumerable<ProductDTO>> GetAllProductsAsync(string sort);
                var products = await work.productRepositry.GetAllProductsAsync(prouductParams);
              
                if (products == null)
                {
                    return BadRequest(new ResponseAPI(400));
                }
                var totalCount = await work.productRepositry.CountNumberOfProuductsAsync();
               
                return Ok(new Pagination<ProductDTO>(prouductParams.PageNumber, prouductParams.PageSize, totalCount, products.ToList()));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult>getById(int id)
        {
            try
            {
                var product = await work.productRepositry.GetByIdAsync(id, x => x.category, x => x.photos);
                var result = mapper.Map<ProductDTO>(product);
                if (product == null)
                {
                    return BadRequest(new ResponseAPI(400, $"not found product id ={id}"));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add-Product")]
        public async Task<IActionResult> AddProduct(AddProductDTO addProductDTO)
        {
            try
            {
                var product = mapper.Map<Product>(addProductDTO);
                await work.productRepositry.AddAsync(addProductDTO);
                return Ok(new ResponseAPI(200, "Product added successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseAPI(400,ex.Message));
            }
        }

        [HttpPut("Update-Product")]
        public async Task<IActionResult>Update(UpdateProductDTO updateProductDTO)
        {
            try
            {
                await work.productRepositry.UpdateAsync(updateProductDTO);
                return Ok(new ResponseAPI(200, "Product Updated successfully"));
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseAPI(400, ex.Message));
            }
        }
        [HttpDelete("Delete-Product/{id}")]
        public async Task<IActionResult>Delete(int id)
        {
            try
            {
                var product = await work.productRepositry.GetByIdAsync(id,x=>x.photos,x=>x.category);
                await work.productRepositry.DeleteAsync(product);
                return Ok(new ResponseAPI(200, "Product Deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseAPI(400, ex.Message));
            }
        }
    }
}
