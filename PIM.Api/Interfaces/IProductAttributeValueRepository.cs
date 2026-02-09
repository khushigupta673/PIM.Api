using PIM.Api.Models;

namespace PIM.Api.Interfaces
{
    public interface IProductAttributeValueRepository
    {

        Task<IEnumerable<ProductAttributeValue>> GetByProductIdAsync(int productId);

        Task<bool> UpsertAsync(ProductAttributeValue pav);          // insert/update single
        Task<bool> UpsertBulkAsync(int productId, IEnumerable<ProductAttributeValue> values); // insert/update many

        Task<bool> DeleteAsync(int productId, int attributeId);

       

    }
}
