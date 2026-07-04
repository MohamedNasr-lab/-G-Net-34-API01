using AutoMapper;
using E_Commerce.Application.DTOS.Products;
using E_Commerce.Domain.Entites.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    public class ProductProfile:Profile
    {
        public ProductProfile() {

            CreateMap<Product, ProductDto>()
            .ForMember(d => d.ProductBarnd, p => p.MapFrom(s => s.ProductBrand.Name))
            .ForMember(d => d.ProductType, p => p.MapFrom(s => s.ProductType.Name));
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
        }

    }
}
