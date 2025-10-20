using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Data.Dapper
{
    // Infrastructure/ISqlConnectionFactory.cs
  
    public interface ISqlConnectionFactory
    {
        SqlConnection Create();
    }

    // Infrastructure/SqlConnectionFactory.cs
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _cs;
        public SqlConnectionFactory(IConfiguration cfg)
            => _cs = cfg.GetConnectionString("AppDb")
                     ?? throw new InvalidOperationException("Missing AppDb");
        public SqlConnection Create() => new SqlConnection(_cs);
    }

}
