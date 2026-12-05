using QLThiTracNghiem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class ucQuanLyHocSinh : UserControl
    {
        private bool loadingClasses;

        public ucQuanLyHocSinh() {
            InitializeComponent();
            btnSuaHS.Click += btnSuaHS_Click;
            btnXoaHS.Click += btnXoaHS_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtMaHS.MaxLength = 20;
            txtHoTen.MaxLength = 100;
            txtTimKiemHocSinh.MaxLength = 100;
            txtMatKhau.UseSystemPasswordChar = true;
        }

        #region 1. Khởi tạo & Nạp dữ liệu ban đầu

        private void ucQuanLyHocSinh_Load(object sender, EventArgs e) {
            UIStyleHelper.DinhDangGridHienDai(dgvHocSinh);
            UIStyleHelper.DinhDangBo4Nut(btnThemHS, btnSuaHS, btnXoaHS, btnLamMoi);
        }

        // Hàm public để Form chính hoặc Tab khác có thể chủ động kích hoạt làm mới dữ liệu
        public void LoadData() {
            loadingClasses = true;
            try { TaiDanhSachLop(); }
            finally { loadingClasses = false; }
            TaiDanhSachHocSinhTheoLop(cboLocLop.SelectedValue?.ToString() ?? "ALL", txtTimKiemHocSinh.Text);
        }

        // Nạp danh sách Lớp cho cả 2 ComboBox (Nhập liệu & Bộ lọc)
        private void TaiDanhSachLop() {
            try
            {
                DataTable dtLop = Database.ExecuteQuery("sp_LayDanhSachLop", null);

                // ComboBox chọn Lớp trong GroupBox nhập liệu
                cboLop.DataSource = dtLop;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";

                // ComboBox Lọc theo Lớp ở góc trên DataGridView
                DataTable dtLoc = dtLop.Copy();
                DataRow dr = dtLoc.NewRow();
                dr["MaLop"] = "ALL";
                dr["TenLop"] = "-- Tất cả các lớp --";
                dtLoc.Rows.InsertAt(dr, 0);

                cboLocLop.DataSource = dtLoc;
                cboLocLop.DisplayMember = "TenLop";
                cboLocLop.ValueMember = "MaLop";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách Học sinh theo Lớp và Từ khóa tìm kiếm
        private void TaiDanhSachHocSinhTheoLop(string maLop, string tuKhoa = "") {
            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaLop", maLop),
                    new SqlParameter("@TuKhoa", tuKhoa.Trim())
                };

                DataTable dt = Database.ExecuteQuery("sp_TimKiemHocSinh", p);
                dgvHocSinh.DataSource = dt;

                DinhDangGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách học sinh: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangGridView() {
            if (dgvHocSinh.Columns["MaNguoiDung"] != null) dgvHocSinh.Columns["MaNguoiDung"].HeaderText = "Mã học sinh";
            if (dgvHocSinh.Columns["HoTen"] != null) dgvHocSinh.Columns["HoTen"].HeaderText = "Họ và tên";
            if (dgvHocSinh.Columns["NgaySinh"] != null)
                dgvHocSinh.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvHocSinh.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvHocSinh.Columns["GioiTinh"] != null) dgvHocSinh.Columns["GioiTinh"].HeaderText = "Giới tính";
            if (dgvHocSinh.Columns["MaLop"] != null) dgvHocSinh.Columns["MaLop"].HeaderText = "Mã lớp";
        }

        #endregion

        #region 2. Sự kiện Tìm kiếm & Lọc dữ liệu

        private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e) {
            if (loadingClasses || cboLocLop.SelectedValue == null || cboLocLop.SelectedValue.ToString() == "System.Data.DataRowView")
                return;

            string maLop = cboLocLop.SelectedValue.ToString();
            string tuKhoa = txtTimKiemHocSinh != null ? txtTimKiemHocSinh.Text : "";
            TaiDanhSachHocSinhTheoLop(maLop, tuKhoa);
        }

        private void txtTimKiemHocSinh_TextChanged(object sender, EventArgs e) {
            string maLop = cboLocLop.SelectedValue?.ToString() ?? "ALL";
            TaiDanhSachHocSinhTheoLop(maLop, txtTimKiemHocSinh.Text);
        }

        #endregion

        #region 3. Các nút chức năng CRUD (Thêm, Sửa, Xóa, Làm mới)

        private SqlParameter[] ThamSoHocSinh()
        {
            byte[] salt = null, hash = null;
            if (txtMatKhau.Text.Length > 0)
                BLL.NguoiDungBLL.TaoMatKhau(txtMatKhau.Text, out salt, out hash);

            return new[] {
                new SqlParameter("@MaNguoiDung", txtMaHS.Text.Trim()),
                new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                new SqlParameter("@MatKhauSalt", SqlDbType.Binary, 16) { Value = (object)salt ?? DBNull.Value },
                new SqlParameter("@MatKhauHash", SqlDbType.Binary, 32) { Value = (object)hash ?? DBNull.Value },
                new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                new SqlParameter("@GioiTinh", rdoNam.Checked ? "Nam" : "Nữ"),
                new SqlParameter("@MaLop", cboLop.SelectedValue.ToString())
            };
        }

        private void btnThemHS_Click(object sender, EventArgs e) {
            if (!KiemTraHopLeInput(isThemMoi: true)) return;

            try
            {
                SqlParameter[] p = ThamSoHocSinh();

                Database.ExecuteNonQuery("sp_ThemHocSinh", p);
                MessageBox.Show("Thêm mới học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                TaiDanhSachHocSinhTheoLop(cboLocLop.SelectedValue?.ToString() ?? "ALL", txtTimKiemHocSinh.Text);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaHS_Click(object sender, EventArgs e) {
            if (!KiemTraHopLeInput(isThemMoi: false)) return;

            try
            {
                SqlParameter[] p = ThamSoHocSinh();

                int rowsAffected = Database.ExecuteNonQuery("sp_SuaHocSinh", p);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật thông tin học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                    TaiDanhSachHocSinhTheoLop(cboLocLop.SelectedValue?.ToString() ?? "ALL", txtTimKiemHocSinh.Text);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaHS_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtMaHS.Text))
            {
                MessageBox.Show("Vui lòng chọn một học sinh trong danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHS = txtMaHS.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            DialogResult dialogResult = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa học sinh [{hoTen}] (Mã: {maHS}) không?\nHành động này sẽ xóa vĩnh viễn dữ liệu!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    SqlParameter[] p = { new SqlParameter("@MaNguoiDung", maHS) };
                    int rowsAffected = Database.ExecuteNonQuery("sp_XoaHocSinh", p);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa học sinh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                        TaiDanhSachHocSinhTheoLop(cboLocLop.SelectedValue?.ToString() ?? "ALL", txtTimKiemHocSinh.Text);
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) {
            LamMoiForm();
        }

        #endregion

        #region 4. Sự kiện Interaction & Hàm tiện ích (Helpers)

        private void dgvHocSinh_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHocSinh.Rows[e.RowIndex];

                txtMatKhau.Clear();
                txtMaHS.Text = row.Cells["MaNguoiDung"].Value?.ToString().Trim() ?? "";
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString().Trim() ?? ""; // Đã sửa lỗi gán nhầm MaNguoiDung

                if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                string gioiTinh = row.Cells["GioiTinh"].Value?.ToString().Trim() ?? "Nam";
                if (gioiTinh == "Nam") rdoNam.Checked = true;
                else rdoNu.Checked = true;

                if (row.Cells["MaLop"].Value != DBNull.Value && row.Cells["MaLop"].Value != null)
                {
                    cboLop.SelectedValue = row.Cells["MaLop"].Value.ToString().Trim();
                }

                txtMaHS.ReadOnly = true;
            }
        }

        private void LamMoiForm() {
            txtMaHS.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            rdoNam.Checked = true;

            if (cboLop.Items.Count > 0)
                cboLop.SelectedIndex = 0;

            txtMaHS.ReadOnly = false;
            txtMaHS.Focus();
        }

        private bool KiemTraHopLeInput(bool isThemMoi) {
            if (string.IsNullOrWhiteSpace(txtMaHS.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã học sinh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHS.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên học sinh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (isThemMoi && string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return false;
            }

            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        #endregion

        // Tạo hàm public để Form cha có thể kích hoạt
        public void ThucHienThem() => btnThemHS.PerformClick();
        public void ThucHienCapNhat() => btnSuaHS.PerformClick();
        public void ThucHienXoa() => btnXoaHS.PerformClick();
        public void ThucHienLamMoi() => btnLamMoi.PerformClick();
    }
}
