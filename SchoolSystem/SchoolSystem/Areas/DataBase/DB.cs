using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.Areas.DataBase
{
    public class DB
    {
        private readonly IConfiguration _config;
        public string ConnectionStringName { get; set; } = "DefaultConnection";
        public DB(IConfiguration config)
        {
            _config = config;
        }
        public SqlConnection Conn
        {
            get
            {
                return new SqlConnection(_config.GetConnectionString(ConnectionStringName));
            }
        }
    }
}
