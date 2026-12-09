using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QLThiTracNghiem.DTO;

namespace QLThiTracNghiem.BLL
{
    internal class DeThiBLL
    {
        private static SqlConnection TaoKetNoi()
        {
            var settings = ConfigurationManager.ConnectionStrings["ThiTracNghiem"];
            if (settings == null) throw new ConfigurationErrorsException("Thiếu cấu hình kết nối ThiTracNghiem.");
            return new SqlConnection(settings.ConnectionString);
        }

        public DataTable LayBoDeThiNgauNhien(string maMon, int soCau)
        {
            using (var connection = TaoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_SinhDeThiNgauNhien", connection))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaMonHoc", SqlDbType.VarChar, 20).Value = maMon;
                cmd.Parameters.Add("@SoCauHoi", SqlDbType.Int).Value = soCau;
                var result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        public void ChamDiemBaiThi(List<CauHoiThiModel> de, out int soCauDung, out double diemSo)
        {
            soCauDung = de.Count(cau => new HashSet<int>(cau.MaDapAnDaChon).SetEquals(
                cau.DanhSachDapAn.Where(da => da.LaDapAnDung).Select(da => da.MaDapAn)));
            diemSo = Math.Round(10.0 * soCauDung / de.Count, 2);
        }

        public void LuuKetQuaThi(Guid luotThi, string maHS, string maMon, double diem, List<CauHoiThiModel> de)
        {
            var luaChon = new DataTable();
            luaChon.Columns.Add("MaCauHoi", typeof(int));
            luaChon.Columns.Add("MaDapAn", typeof(int));
            foreach (var cau in de)
                foreach (var maDA in cau.MaDapAnDaChon)
                    luaChon.Rows.Add(cau.MaCauHoi, maDA);

            using (var connection = TaoKetNoi())
            using (var cmd = new SqlCommand("dbo.sp_LuuBaiThi", connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@LuotThi", SqlDbType.UniqueIdentifier).Value = luotThi;
                cmd.Parameters.Add("@MaNguoiDung", SqlDbType.VarChar, 20).Value = maHS;
                cmd.Parameters.Add("@MaMonHoc", SqlDbType.VarChar, 20).Value = maMon;
                cmd.Parameters.Add("@DiemSo", SqlDbType.Float).Value = diem;
                var choices = cmd.Parameters.Add("@LuaChon", SqlDbType.Structured);
                choices.TypeName = "dbo.LuaChonThi";
                choices.Value = luaChon;
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
