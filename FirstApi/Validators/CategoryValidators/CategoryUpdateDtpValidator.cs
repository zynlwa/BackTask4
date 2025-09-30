using FirstApi.Dtos.CategoryDtos;
using FluentValidation;

namespace FirstApi.Validators.CategoryValidators
{
    public class CategoryUpdateDtpValidator:AbstractValidator<CategoryUpdateDto>
    {
        public CategoryUpdateDtpValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(c => c.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(c=>c)
                .Custom((c, context) =>
                {
                    if (c.File != null)
                    {
                       if(!c.File.ContentType.Contains("image/"))
                        {
                            context.AddFailure("File", "Only image file.");
                        }
                       if(c.File.Length > 2*1024*1024)
                        {
                            context.AddFailure("File", "Image size must be less than 2MB.");
                        }
                    }
                }
            );
        }

    }
}
