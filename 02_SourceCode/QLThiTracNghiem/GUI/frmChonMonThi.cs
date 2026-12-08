using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QLThiTracNghiem.BLL;

namespace QLThiTracNghiem.GUI
{
    public partial class frmChonMonThi : Form
    {
        public NguoiDung NguoiDungHienTai { get; }

        public frmChonMonThi(NguoiDung nguoiDung)
        {
            InitializeComponent();
            NguoiDungHienTai = nguoiDung;
            lblXinChao.Text = $"Xin chào: {nguoiDung.HoTen} (Mã HS: {nguoiDung.MaNguoiDung})";
            cboMonHoc.DisplayMember = "TenMonHoc";
            cboMonHoc.ValueMember = "MaMonHoc";
            cboMonHoc.SelectedIndexChanged += (sender, e) => CapNhatThongTinMonHoc();
            Load += frmChonMonThi_Load;
        }

        private void frmChonMonThi_Load(object sender, EventArgs e)
        {
            try
            {
                var settings = ConfigurationManager.ConnectionStrings["ThiTracNghiem"];
                if (settings == null)
                    throw new ConfigurationErrorsException("Thiếu cấu hình kết nối ThiTracNghiem.");

                using (var connection = new SqlConnection(settings.ConnectionString))
                using (var command = new SqlCommand("dbo.sp_LayDanhSachMonHoc", connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    var monHoc = new DataTable();
                    adapter.Fill(monHoc);
                    cboMonHoc.DataSource = monHoc;
                    CapNhatThongTinMonHoc();
                }
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException)
            {
                MessageBox.Show(this, "Lỗi tải danh sách môn thi: " + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatThongTinMonHoc()
        {
            var mon = cboMonHoc.SelectedItem as DataRowView;
            if (mon == null)
            {
                lblSoCauHoi.Text = "Chưa có môn thi.";
                lblThoiGian.Text = "";
                return;
            }

            lblSoCauHoi.Text = $"• Số lượng câu hỏi: {mon["SoCauHoi"]} câu (Ngẫu nhiên từ ngân hàng đề)";
            lblThoiGian.Text = $"• Thời gian làm bài: {mon["ThoiGianPhut"]} phút";
        }

        private void btnVaoThi_Click(object sender, EventArgs e)
        {
            var mon = cboMonHoc.SelectedItem as DataRowView;
            if (mon == null || (int)mon["SoCauHoi"] <= 0 || (int)mon["ThoiGianPhut"] <= 0)
            {
                MessageBox.Show(this, "Vui lòng chọn môn đã cấu hình số câu hỏi và thời gian thi.",
                    "Chưa thể vào thi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var form = new frmLamBaiThi(NguoiDungHienTai.MaNguoiDung, NguoiDungHienTai.HoTen,
                (string)mon["MaMonHoc"], (string)mon["TenMonHoc"], (int)mon["SoCauHoi"], (int)mon["ThoiGianPhut"]))
                form.ShowDialog(this);
        }

        private void btnDangXuat_Click(object sender, EventArgs e) {
            DialogResult confirm = MessageBox.Show(
          "Bạn có chắc chắn muốn đăng xuất khỏi tài khoản hiện tại?",
          "Xác nhận đăng xuất",
          MessageBoxButtons.YesNo,
          MessageBoxIcon.Question
      );

            if (confirm == DialogResult.Yes)
            {

                // Đóng Form Quản lý hiện tại
                this.Close();
            }
        }
    }
}
