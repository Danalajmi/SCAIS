using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCAIS
{
    internal static class Database
    {
        private static readonly string cs =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
          AttachDbFilename=|DataDirectory|\SCAISDB.mdf;
          Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }
    }
}
