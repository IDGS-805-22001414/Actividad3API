using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ApiDemoAlond.Data
{
    public class ConexionSQL
    {
        private readonly IConfiguration _configuration;
        private readonly string _cadenaSQL;

        public ConexionSQL(IConfiguration configuration)
        {
            _configuration = configuration;
            _cadenaSQL = _configuration.GetConnectionString("ConexionSQL");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_cadenaSQL);
        }
    }
}
