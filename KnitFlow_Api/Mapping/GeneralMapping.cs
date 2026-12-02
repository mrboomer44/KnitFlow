using AutoMapper;
using KnitFlow_Api.Dtos.UserDto;
using KnitFlow_Api.Entities;

namespace KnitFlow_Api.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<User, ResultUserDto>().ReverseMap();
            CreateMap<CreateUserDto, User>();
        }
    }
}
