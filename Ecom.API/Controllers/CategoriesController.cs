using Ecom.Core.DTO;
using Ecom.Core.Interfaces;
using Ecom.Core.Entities.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
   
    public class CategoriesController : BaseController
    {
        public CategoriesController(IUnitOfWork work) : base(work)
        {

        }
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await work.categoryRepositry.GetAllAsync();
                if (categories == null )
                {
                    return BadRequest();
                }
                return Ok(categories);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message);
            }
               
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetbyId(int id)
        {
            try
            {
                var category = await work.categoryRepositry.GetByIdAsync(id);
                if (category == null)
                {
                    return BadRequest();
                }
                return Ok(category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("add-category")]
        public async Task<IActionResult> AddCategory(CategoryDTO categoryDTO)
        {
            try
            {
                var category = new Category()
                {
                    Name = categoryDTO.Name,
                    Description = categoryDTO.Description,
                   
                };
                  await work.categoryRepositry.AddAsync(category);
                  return Ok(new {message="Item has been Added"});
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
