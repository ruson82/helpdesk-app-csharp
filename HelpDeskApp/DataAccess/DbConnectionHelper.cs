using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace HelpDeskApp.DataAccess
{
    public static class DbConnectionHelper
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["HelpDeskDB"].ConnectionString;
            return new SqlConnection(connectionString);
        }
    }
}
