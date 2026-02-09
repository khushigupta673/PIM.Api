using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class ProductAttributeValueRepository : IProductAttributeValueRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<ProductAttributeValueRepository> _logger;

        public ProductAttributeValueRepository(IDbConnectionFactory db, ILogger<ProductAttributeValueRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<bool> DeleteAsync(int productId, int attributeId)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                DELETE FROM ProductAttributeValues
                WHERE ProductId=@ProductId AND AttributeId=@AttributeId;", conn);

                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@AttributeId", attributeId);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting attribute value P:{ProductId} A:{AttributeId}", productId, attributeId);
                throw;
            }

        }

        public async Task<IEnumerable<ProductAttributeValue>> GetByProductIdAsync(int productId)

        {
            var list = new List<ProductAttributeValue>();

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT ProductId, AttributeId, Value
                FROM ProductAttributeValues
                WHERE ProductId = @ProductId
                ORDER BY AttributeId;", conn);

                cmd.Parameters.AddWithValue("@ProductId", productId);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                while (await r.ReadAsync())
                {
                    list.Add(new ProductAttributeValue
                    {
                        ProductId = r.GetInt32(0),
                        AttributeId = r.GetInt32(1),
                        Value = r.GetString(2)
                    });
                }

                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching attribute values for product {ProductId}", productId);
                throw;
            }
        }


        public async Task<bool> UpsertAsync(ProductAttributeValue pav)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM ProductAttributeValues WHERE ProductId=@ProductId AND AttributeId=@AttributeId)
                    UPDATE ProductAttributeValues SET Value=@Value
                    WHERE ProductId=@ProductId AND AttributeId=@AttributeId
                ELSE
                    INSERT INTO ProductAttributeValues (ProductId, AttributeId, Value)
                    VALUES (@ProductId, @AttributeId, @Value);", conn);

                cmd.Parameters.AddWithValue("@ProductId", pav.ProductId);
                cmd.Parameters.AddWithValue("@AttributeId", pav.AttributeId);
                cmd.Parameters.AddWithValue("@Value", pav.Value);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while upserting attribute value P:{ProductId} A:{AttributeId}", pav.ProductId, pav.AttributeId);
                throw;
            }

        }

        public async Task<bool> UpsertBulkAsync(int productId, IEnumerable<ProductAttributeValue> values)
        {

            try
            {
                using var conn = _db.CreateConnection();
                await conn.OpenAsync();

                using var tx = conn.BeginTransaction();

                try
                {
                    foreach (var v in values)
                    {
                        using var cmd = new SqlCommand(@"
                        IF EXISTS (SELECT 1 FROM ProductAttributeValues WHERE ProductId=@ProductId AND AttributeId=@AttributeId)
                            UPDATE ProductAttributeValues SET Value=@Value
                            WHERE ProductId=@ProductId AND AttributeId=@AttributeId
                        ELSE
                            INSERT INTO ProductAttributeValues (ProductId, AttributeId, Value)
                            VALUES (@ProductId, @AttributeId, @Value);", conn, tx);

                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.Parameters.AddWithValue("@AttributeId", v.AttributeId);
                        cmd.Parameters.AddWithValue("@Value", v.Value);

                        await cmd.ExecuteNonQueryAsync();
                    }

                    await tx.CommitAsync();
                    return true;
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while bulk upserting attribute values for product {ProductId}", productId);
                throw;
            }

        }
    }
}
