using AutoMapper;
using FirstApi.Data;
using FirstApi.Dtos.CategoryDtos;
using FirstApi.Helpers;
using FirstApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController
        (AppDbContext appDbContext,
        IMapper mapper
        )
        : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            var categories = appDbContext.Categories
                .Include(c=>c.Products)
                .ToList();
            var categoriesReturnDto = mapper.Map<List<CategoryReturnDto>>(categories);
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
            var categoryReturnDto = mapper.Map<CategoryReturnDto>(category);
            return Ok(categoryReturnDto);
        }
        [HttpPost]
        public ActionResult<Category> CreateCategory([FromForm]CategoryCreateDto categoryCreateDto)
        {
            var category =mapper.Map<Category>(categoryCreateDto);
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
        public ActionResult UpdateCategory([FromRoute]int id,[FromForm] CategoryUpdateDto categoryUpdateDto)
        {
            var category = appDbContext.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            string oldImageUrl = category.ImageUrl;
            mapper.Map(categoryUpdateDto, category);
            if (categoryUpdateDto.File != null)
                FileManager.DeleteFile("images", oldImageUrl);
            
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
