using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace QLThiTracNghiem.BLL
{
    public sealed class NguoiDung
    {
        public string MaNguoiDung { get; }
        public string HoTen { get; }
        public string VaiTro { get; }

        internal NguoiDung(string maNguoiDung, string hoTen, string vaiTro)
        {
            MaNguoiDung = maNguoiDung;
            HoTen = hoTen;
            VaiTro = vaiTro;
        }
    }

    internal static class NguoiDungBLL
    {
        private static byte[] BamMatKhau(string password, byte[] salt)
        {
            using (var derive = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
                return derive.GetBytes(32);
        }

        internal static void TaoMatKhau(string password, out byte[] salt, out byte[] hash)
        {
            salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            hash = BamMatKhau(password, salt);
        }

        public static NguoiDung DangNhap(string taiKhoan, string matKhau)
        {
            var settings = ConfigurationManager.ConnectionStrings["ThiTracNghiem"];
            if (settings == null)
                throw new ConfigurationErrorsException("Thiếu cấu hình kết nối ThiTracNghiem.");

            using (var connection = new SqlConnection(settings.ConnectionString))
            using (var command = new SqlCommand("dbo.sp_KiemTraDangNhap", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TaiKhoan", SqlDbType.VarChar, 20).Value = taiKhoan;
                connection.Open();
                using (var row = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!row.Read()) return null;
                    var salt = (byte[])row["MatKhauSalt"];
                    var expected = (byte[])row["MatKhauHash"];
                    var actual = BamMatKhau(matKhau, salt);
                    int difference = 0;
                    for (int i = 0; i < expected.Length; i++)
                        difference |= actual[i] ^ expected[i];
                    if (difference != 0) return null;
                    return new NguoiDung((string)row["MaNguoiDung"], (string)row["HoTen"], (string)row["VaiTro"]);
                }
            }
        }
    }
}
