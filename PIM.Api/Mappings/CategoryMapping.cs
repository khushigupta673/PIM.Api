using Mapster;
using PIM.Api.Dtos;
using PIM.Api.Models;

namespace PIM.Api.Mappings
{
    public class CategoryMapping : IRegister
    {

        public void Register(TypeAdapterConfig config)
        {
            // Entity -> DTO
            config.NewConfig<Category, CategoryDto>()
                .Map(dest => dest.Id, src => src.CategoryId);

            // CreateCommand -> Entity
            config.NewConfig<CreateCategoryCommand, Category>()
                .Map(dest => dest.CategoryId, src => 0); // ignore id on insert

            // UpdateCommand -> Entity
            config.NewConfig<UpdateCategoryCommand, Category>();
        }

    }
}
