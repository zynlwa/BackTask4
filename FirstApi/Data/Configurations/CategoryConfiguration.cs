using FirstApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FirstApi.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(500);
            builder.Property(c => c.CreatedAt).IsRequired().HasDefaultValue(DateTime.Now);
            builder.Property(c => c.UpdatedAt).IsRequired(false);
            builder.Property(c => c.ImageUrl).IsRequired(true).HasMaxLength(200);


        }
    }
}
