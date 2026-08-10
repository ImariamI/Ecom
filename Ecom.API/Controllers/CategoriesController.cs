using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;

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
                if (categories == null)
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
                return Ok(new { message = "Item has been Added" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("Update-category")]
        public async Task<IActionResult> update(UpdateCategoryDTO updateCategoryDTO)
        {
            try
            {
                var category = new Category()
                {
                    Name = updateCategoryDTO.Name,
                    Description = updateCategoryDTO.Description,
                    Id = updateCategoryDTO.id
                };
                await work.categoryRepositry.UpdateAsync(category);
                return Ok(new { massage = "Item has been updated" });

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("delete-category/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await work.categoryRepositry.DeleteAsync(id);
                return Ok(new { message = "Item has been deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
    