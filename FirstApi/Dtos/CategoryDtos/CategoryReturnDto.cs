namespace FirstApi.Dtos.CategoryDtos
{
    public class CategoryReturnDto
    {
       public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string ImageUrl { get; set; }
        public ICollection<ProductsInCategoryReturnDto>? Products { get; set; }
    }
    public class ProductsInCategoryReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
       
    }
}
