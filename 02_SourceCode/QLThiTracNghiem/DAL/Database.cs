using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLThiTracNghiem.DAL
{
    internal class Database
    {
        // Lấy chuỗi kết nối duy nhất từ App.config
        private static string connectionString = ConfigurationManager.ConnectionStrings["ThiTracNghiem"].ConnectionString;

        // 1. Dùng cho các Stored Procedure SELECT (Trả về DataTable)
        public static DataTable ExecuteQuery(string spName, SqlParameter[] parameters = null) {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 2. Dùng cho các Stored Procedure Thêm / Sửa / Xóa (ExecuteNonQuery)
        public static int ExecuteNonQuery(string spName, SqlParameter[] parameters = null) {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

    }
}

