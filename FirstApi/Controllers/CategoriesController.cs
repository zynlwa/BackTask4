using FirstApi.Data;
using FirstApi.Dtos.CategoryDtos;
using FirstApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController
        (AppDbContext appDbContext)
        : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            var categories = appDbContext.Categories
                .Include(c=>c.Products)
                .ToList();
            var categoriesReturnDto = categories.Select(category => new CategoryReturnDto
            {
               
                Name = category.Name,
                Description = category.Description,
                Products = category.Products?.Select(product => new ProductsInCategoryReturnDto
                {
                    Id = product.Id,
                    Name = product.Name
                }).ToList()
            }).ToList();
            return Ok(categoriesReturnDto);
        }
        [HttpGet("{id}")]
        public ActionResult<Category> GetCategoryById(int id)
        {
            var category = appDbContext.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            var categoryReturnDto = new CategoryReturnDto
            {
               
                Name = category.Name,
                Description = category.Description,
                CreatedAt= category.CreatedAt,
                UpdatedAt= category.UpdatedAt,
                Products = category.Products?.Select(product => new ProductsInCategoryReturnDto
                {
                    Id = product.Id,
                    Name = product.Name
                }).ToList()
            };
            return Ok(categoryReturnDto);
        }
        [HttpPost]
        public ActionResult<Category> CreateCategory(CategoryCreateDto categoryCreateDto)
        {
            var category = new Category
            {
                Name = categoryCreateDto.Name,
                Description = categoryCreateDto.Description,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.Categories.Add(category);
            appDbContext.SaveChanges();
            return Ok(category);
        }
        [HttpPost]
        [Route("bulk")]
        public ActionResult CreateCategories(List<Category> categories)
        {
           
            appDbContext.Categories.AddRange(categories);
            appDbContext.SaveChanges();
            return Ok(categories);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateCategory([FromRoute]int id,[FromBody] Category updatedCategory)
        {
            var category = appDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = updatedCategory.Name;
            category.Description = updatedCategory.Description;
            category.UpdatedAt = DateTime.UtcNow;
            appDbContext.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteCategory(int id)
        {
            var category = appDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            appDbContext.Categories.Remove(category);
            appDbContext.SaveChanges();
            return NoContent();
        }
        [HttpPatch("{id}")]
        public ActionResult RenameCategory(int id, string newName)
        {
            var category = appDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = newName;
            category.UpdatedAt = DateTime.UtcNow;
            appDbContext.SaveChanges();
            return NoContent();

        }

    }
}
