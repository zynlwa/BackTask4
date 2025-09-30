using AutoMapper;
using FirstApi.Dtos.CategoryDtos;
using FirstApi.Helpers;
using FirstApi.Models;

namespace FirstApi.Mapper
{
    public class MapProfile:Profile
    {
        public MapProfile(IHttpContextAccessor httpContextAccessor)
        {
            var request = httpContextAccessor.HttpContext.Request;
            var uriBuilder= new UriBuilder(request.Scheme,request.Host.Host,(int)request.Host.Port);
            var path = uriBuilder.Uri.AbsolutePath;
            // CreateMap<Source, Destination>();
            CreateMap<Product, ProductsInCategoryReturnDto>();
            CreateMap<Category,CategoryReturnDto>()
            .ForMember(dest=>dest.ImageUrl,opt=>opt.MapFrom(src=>path+"images/"+src.ImageUrl))
            .ForMember(dest=>dest.Products,opt=>opt.MapFrom(src=>src.Products));

            CreateMap<CategoryCreateDto,Category>()
                .ForMember(dest=>dest.ImageUrl,opt=>opt.MapFrom(src=>src.File.SaveFile("images")));

            CreateMap<CategoryUpdateDto, Category>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.ImageUrl, opt => {
                    opt.Condition(src => src.File != null);
                    opt.MapFrom(src => src.File!.SaveFile("images"));
                    }
                );






        }

    }
}
