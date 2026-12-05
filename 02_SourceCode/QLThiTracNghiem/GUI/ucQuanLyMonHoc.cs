using QLThiTracNghiem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class ucQuanLyMonHoc : UserControl
    {
        private bool _isLoaded = false;

        public ucQuanLyMonHoc() {
            InitializeComponent();
            txtMaMon.MaxLength = 20;
            txtTenMon.MaxLength = txtTimKiemMonHoc.MaxLength = 100;
            dgvMonHoc.ReadOnly = true;
            dgvMonHoc.AllowUserToAddRows = dgvMonHoc.AllowUserToDeleteRows = false;
        }

        #region 1. Khởi tạo & Tải dữ liệu

        private void ucQuanLyMonHoc_Load(object sender, EventArgs e) {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            UIStyleHelper.DinhDangGridHienDai(dgvMonHoc);
            UIStyleHelper.DinhDangBo4Nut(btnThemMon, btnSuaMon, btnXoaMon, btnLamMoiMon);

            if (!_isLoaded)
            {
                LoadData();
                _isLoaded = true;
            }
        }

        public void LoadData() {
            string tuKhoa = txtTimKiemMonHoc != null ? txtTimKiemMonHoc.Text : "";
            TaiDanhSachMonHoc(tuKhoa);
        }

        private void TaiDanhSachMonHoc(string tuKhoa = "") {
            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@TuKhoa", tuKhoa.Trim())
                };

                DataTable dt = Database.ExecuteQuery("sp_TimKiemMonHoc", p);
                dgvMonHoc.DataSource = dt;

                DinhDangGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách môn học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangGridView() {
            if (dgvMonHoc.Columns["MaMonHoc"] != null) dgvMonHoc.Columns["MaMonHoc"].HeaderText = "Mã môn học";
            if (dgvMonHoc.Columns["TenMonHoc"] != null) dgvMonHoc.Columns["TenMonHoc"].HeaderText = "Tên môn học";
            if (dgvMonHoc.Columns["SoCauHoi"] != null) dgvMonHoc.Columns["SoCauHoi"].HeaderText = "Số câu hỏi";
            if (dgvMonHoc.Columns["ThoiGianPhut"] != null) dgvMonHoc.Columns["ThoiGianPhut"].HeaderText = "Thời gian (phút)";
        }

        #endregion

        #region 2. Sự kiện Tìm kiếm & CellClick DataGridView

        // Sự kiện TextChanged cho ô tìm kiếm
        private void txtTimKiemMonHoc_TextChanged(object sender, EventArgs e) {
            TaiDanhSachMonHoc(txtTimKiemMonHoc.Text);
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];

                txtMaMon.Text = row.Cells["MaMonHoc"].Value?.ToString().Trim() ?? "";
                txtTenMon.Text = row.Cells["TenMonHoc"].Value?.ToString().Trim() ?? "";

                if (row.Cells["SoCauHoi"].Value != DBNull.Value && row.Cells["SoCauHoi"].Value != null)
                    nudSoCauHoi.Value = Convert.ToInt32(row.Cells["SoCauHoi"].Value);

                if (row.Cells["ThoiGianPhut"].Value != DBNull.Value && row.Cells["ThoiGianPhut"].Value != null)
                    nudThoiGian.Value = Convert.ToInt32(row.Cells["ThoiGianPhut"].Value);

                txtMaMon.ReadOnly = true;
            }
        }

        #endregion

        #region 3. Chức năng CRUD (Thêm, Sửa, Xóa, Làm mới)

        private void btnThemMon_Click(object sender, EventArgs e) {
            if (!KiemTraHopLeInput(isThemMoi: true)) return;

            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaMonHoc", txtMaMon.Text.Trim().ToUpper()),
                    new SqlParameter("@TenMonHoc", txtTenMon.Text.Trim()),
                    new SqlParameter("@SoCauHoi", (int)nudSoCauHoi.Value),
                    new SqlParameter("@ThoiGianPhut", (int)nudThoiGian.Value)
                };

                Database.ExecuteNonQuery("sp_ThemMonHoc", p);

                MessageBox.Show("Thêm mới môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiForm();
                LoadData();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaMon_Click(object sender, EventArgs e) {
            if (!KiemTraHopLeInput(isThemMoi: false)) return;

            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaMonHoc", txtMaMon.Text.Trim().ToUpper()),
                    new SqlParameter("@TenMonHoc", txtTenMon.Text.Trim()),
                    new SqlParameter("@SoCauHoi", (int)nudSoCauHoi.Value),
                    new SqlParameter("@ThoiGianPhut", (int)nudThoiGian.Value)
                };

                int rows = Database.ExecuteNonQuery("sp_SuaMonHoc", p);

                if (rows > 0)
                {
                    MessageBox.Show("Cập nhật môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LamMoiForm();
                    LoadData();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn môn học cần xóa trong bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMon = txtMaMon.Text.Trim();
            string tenMon = txtTenMon.Text.Trim();

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa môn học [{tenMon}] (Mã: {maMon}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    SqlParameter[] p = new SqlParameter[]
                    {
                        new SqlParameter("@MaMonHoc", maMon)
                    };

                    int rows = Database.ExecuteNonQuery("sp_XoaMonHoc", p);

                    if (rows > 0)
                    {
                        MessageBox.Show("Xóa môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LamMoiForm();
                        LoadData();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoiMon_Click(object sender, EventArgs e) {
            LamMoiForm();
        }

        #endregion

        #region 4. Hàm tiện ích & Validation

        private void LamMoiForm() {
            txtMaMon.Clear();
            txtTenMon.Clear();
            nudSoCauHoi.Value = 10;
            nudThoiGian.Value = 15;

            txtMaMon.ReadOnly = false;
            txtMaMon.Focus();
        }

        private bool KiemTraHopLeInput(bool isThemMoi) {
            if (isThemMoi && string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaMon.Focus();
                return false;
            }

            if (!isThemMoi && string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn môn học cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return false;
            }

            return true;
        }

        #endregion

        // Tạo hàm public để Form cha có thể kích hoạt
        public void ThucHienThem() => btnThemMon.PerformClick();
        public void ThucHienCapNhat() => btnSuaMon.PerformClick();
        public void ThucHienXoa() => btnXoaMon.PerformClick();
        public void ThucHienLamMoi() => btnLamMoiMon.PerformClick();
    }
}
