using QLThiTracNghiem.BLL;
using System;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class frmMainGiaoVien : Form
    {
        public NguoiDung NguoiDungHienTai { get; }
        private readonly ucQuanLyHocSinh hocSinh = new ucQuanLyHocSinh { Dock = DockStyle.Fill };
        private readonly ucQuanLyMonHoc monHoc = new ucQuanLyMonHoc { Dock = DockStyle.Fill };
        private readonly ucQuanLyCauHoi cauHoi = new ucQuanLyCauHoi { Dock = DockStyle.Fill };
        private readonly ucQuanLyCauHoi baoCao = new ucBaoCao { Dock = DockStyle.Fill };

        public frmMainGiaoVien(NguoiDung nguoiDung) {
            InitializeComponent();
            NguoiDungHienTai = nguoiDung;
            tpQuanLyMonHoc.Controls.Add(monHoc);
            tpQuanLyHocSinh.Controls.Add(hocSinh);
            tpQuanLyCauHoi.Controls.Add(cauHoi);
            tpBaoCao.Controls.Add(baoCao);
            tabMain.SelectedIndexChanged += (sender, e) =>
            {
                if (tabMain.SelectedTab == tpQuanLyHocSinh) hocSinh.LoadData();
                else if (tabMain.SelectedTab == tpQuanLyMonHoc) monHoc.LoadData();
                else if (tabMain.SelectedTab == tpQuanLyCauHoi) cauHoi.LoadData();
                else if (tabMain.SelectedTab == tpBaoCao) baoCao.LoadData();
            };
        }

        private void tsmQuanLyMonHoc_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyMonHoc;
        private void tsmQuanLyHS_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyHocSinh;
        private void tsmQuanLyCauHoi_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpQuanLyCauHoi;
        private void tsmBaoCao_Click(object sender, EventArgs e) => tabMain.SelectedTab = tpBaoCao;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (tabMain.SelectedTab == tpQuanLyHocSinh)
            {
                switch (keyData)
                {
                    case Keys.Control | Keys.N: hocSinh.ThucHienThem(); return true;
                    case Keys.Control | Keys.S: hocSinh.ThucHienCapNhat(); return true;
                    case Keys.Control | Keys.D: hocSinh.ThucHienXoa(); return true;
                    case Keys.Control | Keys.L:
                    case Keys.F5: hocSinh.ThucHienLamMoi(); return true;
                }
            }
            if (tabMain.SelectedTab == tpQuanLyMonHoc)
            {
                switch (keyData)
                {
                    case Keys.Control | Keys.N: monHoc.ThucHienThem(); return true;
                    case Keys.Control | Keys.S: monHoc.ThucHienCapNhat(); return true;
                    case Keys.Control | Keys.D: monHoc.ThucHienXoa(); return true;
                    case Keys.Control | Keys.L:
                    case Keys.F5:
                        monHoc.ThucHienLamMoi(); return true;


                }
            }

            if (tabMain.SelectedTab == tpQuanLyCauHoi)
            {
                switch (keyData)
                {
                    case Keys.Control | Keys.N: cauHoi.ThucHienThem(); return true;
                    case Keys.Control | Keys.S: cauHoi.ThucHienCapNhat(); return true;
                    case Keys.Control | Keys.D: cauHoi.ThucHienXoa(); return true;
                    case Keys.Control | Keys.L:
                    case Keys.F5: cauHoi.ThucHienLamMoi(); return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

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

