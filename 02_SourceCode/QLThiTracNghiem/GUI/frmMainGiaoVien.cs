using System;
using System.Windows.Forms;
using QLThiTracNghiem.BLL;

namespace QLThiTracNghiem.GUI
{
    public partial class frmMainGiaoVien : Form
    {
        public NguoiDung NguoiDungHienTai { get; }

        public frmMainGiaoVien(NguoiDung nguoiDung)
        {
            InitializeComponent();
            tpBaoCao.Controls.Add(new ucBaoCao { Dock = DockStyle.Fill });
            NguoiDungHienTai = nguoiDung;
        }

        private void tsmQuanLyMonHoc_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyMonHoc;
        private void tsmQuanLyHS_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyHocSinh;
        private void tsmQuanLyCauHoi_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyCauHoi;
        private void tsmBaoCao_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpBaoCao;

        private void tsmDangXuat_Click(object sender, EventArgs e) {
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

        // ============================================================================
        // CHỨC NĂNG THOÁT ỨNG DỤNG (tsmThoat_Click)
        // ============================================================================
        private void tsmThoat_Click(object sender, EventArgs e) {
            DialogResult confirm = MessageBox.Show(
                                    "Bạn có chắc chắn muốn đóng toàn bộ ứng dụng?",
                                    "Xác nhận thoát",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                        );

            if (confirm == DialogResult.Yes)
            {
                // Dừng và giải phóng toàn bộ tiến trình ứng dụng
                Application.Exit();
            }
        }

    }
}

