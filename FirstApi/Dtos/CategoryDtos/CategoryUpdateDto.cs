namespace FirstApi.Dtos.CategoryDtos
{
    public class CategoryUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile? File { get; set; }
    }
}
