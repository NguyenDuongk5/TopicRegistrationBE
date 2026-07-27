using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;

namespace TopicRegistration.Repo.Base
{
    public class DatabaseContext : IDatabaseContext
    {
        private readonly IConfiguration _configuration;

        public DatabaseContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(
_configuration.GetConnectionString("DefaultConnection"));        }
    }
}