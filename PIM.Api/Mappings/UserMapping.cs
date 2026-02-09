using Mapster;
using PIM.Api.Dtos;
using PIM.Api.Models;

namespace PIM.Api.Mappings
{

    public class UserMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Entity -> DTO
            config.NewConfig<User, UsersDto>()
                .Map(dest => dest.Id, src => src.UserId)
                .Map(dest => dest.RoleName, src => src.RoleName ?? "");

            // CreateCommand -> Entity (Password handled separately, so ignore PasswordHash here)
            config.NewConfig<CreateUserCommand, User>()
                .Map(dest => dest.UserId, src => 0)
                .Ignore(dest => dest.PasswordHash);

            // UpdateCommand -> Entity (NewPassword handled separately)
            config.NewConfig<UpdateUserCommand, User>()
                .Ignore(dest => dest.PasswordHash);
        }
    }

}
