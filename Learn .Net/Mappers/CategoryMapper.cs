using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;

namespace Learn_.Net.Mappers
{
    public class CategoryMapper: Profile
    {
        public CategoryMapper()
        {
            CreateMap<Category, CategoryDTO>();

            CreateMap<CreateCategoryDTO, Category>();

            CreateMap<UpdateCategoryDTO, Category>();
        }
    
    }
}
 