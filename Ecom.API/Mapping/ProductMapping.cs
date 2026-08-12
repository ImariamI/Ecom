using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;

namespace Ecom.API.Mapping
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<Product,ProductDTO>().ForMember(x=>x.CategoryName,op=>op.MapFrom(src=>src.category.Name)).ReverseMap();
            CreateMap<Photo,PhotoDTO>().ReverseMap();
            CreateMap<AddProductDTO,Product>()
                .ForMember(m=>m.photos ,op=>op.Ignore())
                .ReverseMap();
            CreateMap<UpdateProductDTO, Product>()
               .ForMember(m => m.photos, op => op.Ignore())
               .ReverseMap();
        }
    }
}
