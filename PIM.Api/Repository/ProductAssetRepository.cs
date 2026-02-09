using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class ProductAssetRepository : IProductAssetRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<ProductAssetRepository> _logger;

        public ProductAssetRepository(IDbConnectionFactory db, ILogger<ProductAssetRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<int> CreateAsync(ProductAsset pa)
        {
            // Note: This returns 0 or 1 really, or could be void. 
            // The interface says Task<bool> in my previous thought, but I need to check what I actually wrote in the interface file.
            // I wrote: Task<bool> CreateAsync(ProductAsset pa);
            
            return (await UpsertAsync(pa)) ? 1 : 0; 
        }

        async Task<bool> IProductAssetRepository.CreateAsync(ProductAsset pa)
        {
             try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                INSERT INTO ProductAssets (ProductId, AssetId, IsPrimary, SortOrder)
                VALUES (@ProductId, @AssetId, @IsPrimary, @SortOrder);", conn);

                cmd.Parameters.AddWithValue("@ProductId", pa.ProductId);
                cmd.Parameters.AddWithValue("@AssetId", pa.AssetId);
                cmd.Parameters.AddWithValue("@IsPrimary", pa.IsPrimary);
                cmd.Parameters.AddWithValue("@SortOrder", pa.SortOrder);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while creating product asset P:{P} A:{A}", pa.ProductId, pa.AssetId);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int productId, int assetId)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                DELETE FROM ProductAssets
                WHERE ProductId = @ProductId AND AssetId = @AssetId;", conn);

                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@AssetId", assetId);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting product asset P:{P} A:{A}", productId, assetId);
                throw;
            }
        }

        public async Task<ProductAsset?> GetAsync(int productId, int assetId)
        {
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT ProductId, AssetId, IsPrimary, SortOrder
                FROM ProductAssets
                WHERE ProductId = @ProductId AND AssetId = @AssetId;", conn);

                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@AssetId", assetId);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                if (!await r.ReadAsync()) return null;

                return new ProductAsset
                {
                    ProductId = r.GetInt32(0),
                    AssetId = r.GetInt32(1),
                    IsPrimary = r.GetBoolean(2),
                    SortOrder = r.GetInt32(3)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching product asset P:{P} A:{A}", productId, assetId);
                throw;
            }
        }

        public async Task<IEnumerable<ProductAsset>> GetByProductIdAsync(int productId)
        {
            var list = new List<ProductAsset>();
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT ProductId, AssetId, IsPrimary, SortOrder
                FROM ProductAssets
                WHERE ProductId = @ProductId
                ORDER BY SortOrder;", conn);

                cmd.Parameters.AddWithValue("@ProductId", productId);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                while (await r.ReadAsync())
                {
                    list.Add(new ProductAsset
                    {
                        ProductId = r.GetInt32(0),
                        AssetId = r.GetInt32(1),
                        IsPrimary = r.GetBoolean(2),
                        SortOrder = r.GetInt32(3)
                    });
                }

                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching product assets for product {Id}", productId);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(ProductAsset pa)
        {
             try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                UPDATE ProductAssets
                SET IsPrimary = @IsPrimary,
                    SortOrder = @SortOrder
                WHERE ProductId = @ProductId AND AssetId = @AssetId;", conn);

                cmd.Parameters.AddWithValue("@ProductId", pa.ProductId);
                cmd.Parameters.AddWithValue("@AssetId", pa.AssetId);
                cmd.Parameters.AddWithValue("@IsPrimary", pa.IsPrimary);
                cmd.Parameters.AddWithValue("@SortOrder", pa.SortOrder);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while updating product asset P:{P} A:{A}", pa.ProductId, pa.AssetId);
                throw;
            }
        }
        
        // Helper
        private async Task<bool> UpsertAsync(ProductAsset pa) {
             // Not exposed in interface, just internal helper if needed or just use CreateAsync logic
             return await ((IProductAssetRepository)this).CreateAsync(pa);
        }
    }
}
