using Microsoft.Data.SqlClient;
using PIM.Api.Data;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Repository
{
    public class CategoryRepository : ICategoryRepository
    {

        private readonly IDbConnectionFactory _db;
        private readonly ILogger<CategoryRepository> _logger;
        public CategoryRepository(IDbConnectionFactory db, ILogger<CategoryRepository> logger)
        {
            _db = db;
            _logger = logger;
        }
        public async Task<int> CreateAsync(Category c)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                INSERT INTO Categories (Name, ParentCategoryId, IsActive)
                OUTPUT INSERTED.CategoryId
                VALUES (@Name, @ParentId, @IsActive);", conn);

                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@ParentId", (object?)c.ParentCategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", c.IsActive);

                await conn.OpenAsync();
                return (int)await cmd.ExecuteScalarAsync();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while creating category {Name}", c.Name);
                throw;
            }

        }

        public async Task<bool> DeleteAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while deleting category {Id}", id);
                throw;
            }

        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {


            var list = new List<Category>();

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                    SELECT CategoryId, Name, ParentCategoryId, IsActive, CreatedAt
                    FROM Categories
                    ORDER BY CategoryId DESC;", conn);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new Category
                    {
                        CategoryId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        ParentCategoryId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                        IsActive = reader.GetBoolean(3),
                        CreatedAt = reader.GetDateTime(4)
                    });
                }

                return list;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error occurred while fetching categories.");
                throw; // let controller return proper error
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while fetching categories.");
                throw;
            }

        }

        public async Task<Category?> GetByIdAsync(int id)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                SELECT CategoryId, Name, ParentCategoryId, IsActive, CreatedAt
                FROM Categories
                WHERE CategoryId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", id);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync()) return null;

                return new Category
                {
                    CategoryId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    ParentCategoryId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    IsActive = reader.GetBoolean(3),
                    CreatedAt = reader.GetDateTime(4)
                };
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while fetching category {Id}", id);
                throw;
            }

        }

        public async Task<bool> UpdateAsync(Category c)
        {

            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(@"
                UPDATE Categories
                SET Name = @Name,
                    ParentCategoryId = @ParentId,
                    IsActive = @IsActive
                WHERE CategoryId = @Id;", conn);

                cmd.Parameters.AddWithValue("@Id", c.CategoryId);
                cmd.Parameters.AddWithValue("@Name", c.Name);
                cmd.Parameters.AddWithValue("@ParentId", (object?)c.ParentCategoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", c.IsActive);

                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error while updating category {Id}", c.CategoryId);
                throw;
            }

        }
    }
}
