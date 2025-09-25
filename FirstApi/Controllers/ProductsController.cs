using FirstApi.Data;
using FirstApi.Dtos.ProductDtos;
using FirstApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController
        (AppDbContext appDbContext) 
        : ControllerBase
    {  
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            var products = appDbContext.Products
                .Include(product => product.Category)
                .ToList();
            var productsReturnDto = products.Select(product => new ProductReturnDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                }
            }).ToList();


            return Ok(products);
        }
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var product = appDbContext.Products
                .Include(product => product.Category)
                .FirstOrDefault(p => p.Id == id);


            if (product == null)
            {
                return NotFound();
            }
            var productReturnDto = new ProductReturnDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Category = new CategoryInProductReturnDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description
                }
            };
            return Ok(productReturnDto);
        }
        [HttpPost]
        public ActionResult<Product> CreateProduct(ProductCreateDto productCreateDto)
        {
            var category = appDbContext.Categories.Find(productCreateDto.CategoryId);
            if (category == null)
            {
                return BadRequest("Invalid CategoryId");
            }
            var product = new Product
            {
                Name = productCreateDto.Name,
                Price = productCreateDto.Price,
                CategoryId = productCreateDto.CategoryId,
                CreatedAt = DateTime.UtcNow
            };
            appDbContext.Products.Add(product);
            appDbContext.SaveChanges();
            return StatusCode(201);
        }
        [HttpPut("{id}")]
        public ActionResult UpdateProduct(int id, Product updatedProduct)
        {
            var product = appDbContext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            appDbContext.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var product = appDbContext.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            appDbContext.Products.Remove(product);
            appDbContext.SaveChanges();
            return NoContent();
        }

    }
}
