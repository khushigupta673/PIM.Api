using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(IDbConnectionFactory db, ILogger<ProductRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<int> CreateAsync(Product p)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                INSERT INTO Products (SKU, Name, Description, Brand, CategoryId, Status, IsPublished)
                OUTPUT INSERTED.ProductId
                VALUES (@SKU, @Name, @Description, @Brand, @CategoryId, @Status, @IsPublished);", conn);

                cmd.Parameters.AddWithValue("@SKU", p.SKU);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Description", (object?)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Brand", (object?)p.Brand ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
                cmd.Parameters.AddWithValue("@Status", p.Status);
                cmd.Parameters.AddWithValue("@IsPublished", p.IsPublished);

                await conn.OpenAsync();
                return (int)await cmd.ExecuteScalarAsync();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while creating product SKU {SKU}", p.SKU);
                throw;
            }

        }

        public async Task<bool> DeleteAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand("DELETE FROM Products WHERE ProductId = @Id;", conn);
                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting product {Id}", id);
                throw;
            }

        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {

            var list = new List<Product>();
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT ProductId, SKU, Name, Description, Brand, CategoryId, Status, IsPublished, CreatedAt, UpdatedAt
                FROM Products
                ORDER BY ProductId DESC;", conn);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                while (await r.ReadAsync())
                {
                    list.Add(new Product
                    {
                        ProductId = r.GetInt32(0),
                        SKU = r.GetString(1),
                        Name = r.GetString(2),
                        Description = r.IsDBNull(3) ? null : r.GetString(3),
                        Brand = r.IsDBNull(4) ? null : r.GetString(4),
                        CategoryId = r.GetInt32(5),
                        Status = r.GetString(6),
                        IsPublished = r.GetBoolean(7),
                        CreatedAt = r.GetDateTime(8),
                        UpdatedAt = r.IsDBNull(9) ? null : r.GetDateTime(9)
                    });
                }

                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching products");
                throw;
            }

        }

        public async Task<Product?> GetByIdAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT ProductId, SKU, Name, Description, Brand, CategoryId, Status, IsPublished, CreatedAt, UpdatedAt
                FROM Products
                WHERE ProductId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var r = await cmd.ExecuteReaderAsync();

                if (!await r.ReadAsync()) return null;

                return new Product
                {
                    ProductId = r.GetInt32(0),
                    SKU = r.GetString(1),
                    Name = r.GetString(2),
                    Description = r.IsDBNull(3) ? null : r.GetString(3),
                    Brand = r.IsDBNull(4) ? null : r.GetString(4),
                    CategoryId = r.GetInt32(5),
                    Status = r.GetString(6),
                    IsPublished = r.GetBoolean(7),
                    CreatedAt = r.GetDateTime(8),
                    UpdatedAt = r.IsDBNull(9) ? null : r.GetDateTime(9)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching product {Id}", id);
                throw;
            }

        }

        public async Task<bool> UpdateAsync(Product p)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                UPDATE Products
                SET SKU = @SKU,
                    Name = @Name,
                    Description = @Description,
                    Brand = @Brand,
                    CategoryId = @CategoryId,
                    Status = @Status,
                    IsPublished = @IsPublished,
                    UpdatedAt = SYSUTCDATETIME()
                WHERE ProductId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", p.ProductId);
                cmd.Parameters.AddWithValue("@SKU", p.SKU);
                cmd.Parameters.AddWithValue("@Name", p.Name);
                cmd.Parameters.AddWithValue("@Description", (object?)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Brand", (object?)p.Brand ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId", p.CategoryId);
                cmd.Parameters.AddWithValue("@Status", p.Status);
                cmd.Parameters.AddWithValue("@IsPublished", p.IsPublished);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while updating product {Id}", p.ProductId);
                throw;
            }

        }
    }
}
