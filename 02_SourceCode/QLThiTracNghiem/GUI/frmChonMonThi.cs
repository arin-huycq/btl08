using System;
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
            btnVaoThi.Enabled = false;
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
