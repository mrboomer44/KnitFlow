using AutoMapper;
using KnitFlow.Dtos.UserDto;
using KnitFlow.Entities;

namespace KnitFlow.Mapping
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
