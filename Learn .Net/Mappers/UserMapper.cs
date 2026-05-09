using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;

namespace Learn_.Net.Mappers
{
    public class UserMapper: Profile
    {
        public UserMapper()
        {
            CreateMap<RegisterDTO, User>()
                .ForMember(dest => dest.Password,
                opt => opt.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)))

                .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => "User"))

                .ForMember(dest => dest.IsActive,
                opt => opt.MapFrom(src => true));


        }
    }
}
