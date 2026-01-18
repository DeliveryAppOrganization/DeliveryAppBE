using AutoMapper;
using Delivery.Model.DTO;
using Delivery.Model.DTO.Auth;
using Delivery.Model.Entities;

namespace Delivery.Services.AutoMapperProfiles
{
    public class UserServiceProfile : Profile
    {
        public UserServiceProfile() 
        {
            CreateMap<RegistrationModel, AppUser>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            CreateMap<AppUser, UserDTO>();
        }
    }
}
