using Microsoft.Data.SqlClient;
using System.Data;

namespace PIM.Api.Data
{
    //public class DbConnectionFactory
    //{

    //    private readonly string _connectionString;

    //    public DbConnectionFactory(IConfiguration configuration)
    //    {
    //        _connectionString = configuration.GetConnectionString("PimDb")
    //            ?? throw new ArgumentNullException("Connection string 'PimDb' not found.");
    //    }

    //    public SqlConnection CreateConnection() => new SqlConnection(_connectionString);

    //}

    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }

    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly IConfiguration _config;
        public DbConnectionFactory(IConfiguration config) => _config = config;

        public SqlConnection CreateConnection()
            => new SqlConnection(_config.GetConnectionString("PimDb"));
    }

}
