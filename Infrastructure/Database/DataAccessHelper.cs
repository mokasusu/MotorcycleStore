using System.Data;
using System.Data.SqlClient;

namespace Quan_ly_ban_xe_may_2025.Infrastructure.Database
{
    public static class DataAccessHelper
    {
        public static DataTable GetDataToTable(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection conn = new DBConnection().Connect();
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                adapter.Fill(dt);
            }
            finally
            {
                DBConnection.Disconnect();
            }
            return dt;
        }
    }
}
