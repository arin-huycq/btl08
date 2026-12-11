using QLThiTracNghiem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class ucQuanLyCauHoi : UserControl
    {
        
        private int currentMaCauHoi = 0;

        public ucQuanLyCauHoi() {
            InitializeComponent();
            dgvCauHoi.ReadOnly = true;
            dgvCauHoi.AllowUserToAddRows = dgvCauHoi.AllowUserToDeleteRows = false;
            txtTimKiemCauHoi.MaxLength = 100;
            cboLocMonHoc.SelectedIndexChanged += cboLocMonHoc_SelectedIndexChanged;
            txtTimKiemCauHoi.TextChanged += txtTimKiemCauHoi_TextChanged;
        }

        #region 1. Sự kiện Load của UserControl / Form

        // Hàm Load bắt buộc có 2 tham số (object sender, EventArgs e)
        private void ucQuanLyCauHoi_Load(object sender, EventArgs e) {
            // Bỏ qua nếu đang mở giao diện thiết kế Visual Studio Designer
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            // 1. Áp dụng phong cách giao diện Flat UI
            UIStyleHelper.DinhDangGridHienDai(dgvCauHoi);
            UIStyleHelper.DinhDangBo4Nut(btnThemCH, btnSuaCH, btnXoaCH, btnLamMoiCH);

        }

        #endregion

        // Hàm public cho phép Form chính hoặc các module khác gọi nạp lại dữ liệu
        public void LoadData() {
            TaiDanhSachMonHoc();
            string maMon = cboLocMonHoc.SelectedValue?.ToString() ?? "ALL";
            string tuKhoa = txtTimKiemCauHoi != null ? txtTimKiemCauHoi.Text : "";
            TaiDanhSachCauHoi(maMon, tuKhoa);
        }

        private void TaiDanhSachMonHoc() {
            cboLocMonHoc.SelectedIndexChanged -= cboLocMonHoc_SelectedIndexChanged;
            try
            {
                DataTable dtMon = Database.ExecuteQuery("sp_LayDanhSachMonHoc");

                string monDangSoan = cboMonHoc.SelectedValue as string;
                string monDangLoc = cboLocMonHoc.SelectedValue as string ?? "ALL";
                cboMonHoc.DisplayMember = "TenMonHoc";
                cboMonHoc.ValueMember = "MaMonHoc";
                cboMonHoc.DataSource = dtMon;
                if (monDangSoan != null) cboMonHoc.SelectedValue = monDangSoan;

                DataTable dtLoc = dtMon.Copy();
                DataRow dr = dtLoc.NewRow();
                dr["MaMonHoc"] = "ALL";
                dr["TenMonHoc"] = "-- Tất cả các môn --";
                dtLoc.Rows.InsertAt(dr, 0);

                cboLocMonHoc.DisplayMember = "TenMonHoc";
                cboLocMonHoc.ValueMember = "MaMonHoc";
                cboLocMonHoc.DataSource = dtLoc;
                cboLocMonHoc.SelectedValue = monDangLoc;
                if (cboLocMonHoc.SelectedIndex < 0) cboLocMonHoc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách môn học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cboLocMonHoc.SelectedIndexChanged += cboLocMonHoc_SelectedIndexChanged;
            }
        }

        private void TaiDanhSachCauHoi(string maMonHoc, string tuKhoa = "") {
            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaMonHoc", maMonHoc),
                    new SqlParameter("@TuKhoa", tuKhoa.Trim())
                };

                DataTable dt = Database.ExecuteQuery("sp_TimKiemCauHoi", p);
                dgvCauHoi.DataSource = dt;

                DinhDangGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách câu hỏi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangGridView() {
            string colMa = dgvCauHoi.Columns.Contains("MaCH") ? "MaCH" : "MaCauHoi";

            if (dgvCauHoi.Columns[colMa] != null) dgvCauHoi.Columns[colMa].HeaderText = "Mã CH";
            if (dgvCauHoi.Columns["NoiDung"] != null) dgvCauHoi.Columns["NoiDung"].HeaderText = "Nội dung câu hỏi";
            if (dgvCauHoi.Columns["TenMonHoc"] != null) dgvCauHoi.Columns["TenMonHoc"].HeaderText = "Môn học";
            if (dgvCauHoi.Columns["SoDapAnDung"] != null) dgvCauHoi.Columns["SoDapAnDung"].HeaderText = "Số ĐA đúng";
            if (dgvCauHoi.Columns["MaMonHoc"] != null) dgvCauHoi.Columns["MaMonHoc"].Visible = false;

            if (dgvCauHoi.Columns[colMa] != null) dgvCauHoi.Columns[colMa].FillWeight = 15;
            if (dgvCauHoi.Columns["TenMonHoc"] != null) dgvCauHoi.Columns["TenMonHoc"].FillWeight = 20;
            if (dgvCauHoi.Columns["NoiDung"] != null) dgvCauHoi.Columns["NoiDung"].FillWeight = 50;
            if (dgvCauHoi.Columns["SoDapAnDung"] != null) dgvCauHoi.Columns["SoDapAnDung"].FillWeight = 15;
        }



        #region 2. Sự kiện Tìm kiếm & Lọc dữ liệu

        private void cboLocMonHoc_SelectedIndexChanged(object sender, EventArgs e) {
            if (cboLocMonHoc.SelectedValue == null || cboLocMonHoc.SelectedValue.ToString() == "System.Data.DataRowView")
                return;

            string maMon = cboLocMonHoc.SelectedValue.ToString();
            string tuKhoa = txtTimKiemCauHoi != null ? txtTimKiemCauHoi.Text : "";
            TaiDanhSachCauHoi(maMon, tuKhoa);
        }

        private void txtTimKiemCauHoi_TextChanged(object sender, EventArgs e) {
            string maMon = cboLocMonHoc.SelectedValue?.ToString() ?? "ALL";
            string tuKhoa = txtTimKiemCauHoi.Text;
            TaiDanhSachCauHoi(maMon, tuKhoa);
        }

        #endregion

        #region 3. Xem chi tiết câu hỏi & 4 Đáp án (CellClick)

        private void dgvCauHoi_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCauHoi.Rows[e.RowIndex];

                string colMa = dgvCauHoi.Columns.Contains("MaCH") ? "MaCH" : "MaCauHoi";
                string strMaCH = row.Cells[colMa].Value?.ToString().Trim() ?? "0";
                currentMaCauHoi = Convert.ToInt32(strMaCH);

                txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString().Trim() ?? "";

                if (row.Cells["MaMonHoc"].Value != DBNull.Value && row.Cells["MaMonHoc"].Value != null)
                {
                    cboMonHoc.SelectedValue = row.Cells["MaMonHoc"].Value.ToString().Trim();
                }

                TaiChiTietDapAn(strMaCH);
            }
        }

        private void TaiChiTietDapAn(string maCauHoi) {
            XoaTrangDapAn();

            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaCauHoi", maCauHoi)
                };

                DataTable dtDapAn = Database.ExecuteQuery("sp_LayChiTietDapAnTheoCauHoi", p);

                if (dtDapAn.Rows.Count >= 1)
                {
                    txtDapAnA.Text = dtDapAn.Rows[0]["NoiDungDapAn"].ToString();
                    chkDungA.Checked = Convert.ToBoolean(dtDapAn.Rows[0]["LaDapAnDung"]);
                }
                if (dtDapAn.Rows.Count >= 2)
                {
                    txtDapAnB.Text = dtDapAn.Rows[1]["NoiDungDapAn"].ToString();
                    chkDungB.Checked = Convert.ToBoolean(dtDapAn.Rows[1]["LaDapAnDung"]);
                }
                if (dtDapAn.Rows.Count >= 3)
                {
                    txtDapAnC.Text = dtDapAn.Rows[2]["NoiDungDapAn"].ToString();
                    chkDungC.Checked = Convert.ToBoolean(dtDapAn.Rows[2]["LaDapAnDung"]);
                }
                if (dtDapAn.Rows.Count >= 4)
                {
                    txtDapAnD.Text = dtDapAn.Rows[3]["NoiDungDapAn"].ToString();
                    chkDungD.Checked = Convert.ToBoolean(dtDapAn.Rows[3]["LaDapAnDung"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đáp án: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 4. Các nút chức năng CRUD (Thêm, Sửa, Xóa, Làm mới)

        private void btnThemCH_Click(object sender, EventArgs e) {
            if (!KiemTraHopLeCauHoi()) return;

            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@NoiDung", txtNoiDung.Text.Trim()),
                    new SqlParameter("@MaMonHoc", cboMonHoc.SelectedValue.ToString()),
                    new SqlParameter("@DapAnA", txtDapAnA.Text.Trim()),
                    new SqlParameter("@DungA", chkDungA.Checked),
                    new SqlParameter("@DapAnB", txtDapAnB.Text.Trim()),
                    new SqlParameter("@DungB", chkDungB.Checked),
                    new SqlParameter("@DapAnC", txtDapAnC.Text.Trim()),
                    new SqlParameter("@DungC", chkDungC.Checked),
                    new SqlParameter("@DapAnD", txtDapAnD.Text.Trim()),
                    new SqlParameter("@DungD", chkDungD.Checked)
                };

                Database.ExecuteNonQuery("sp_ThemCauHoiVoi4DapAn", p);

                MessageBox.Show("Thêm mới câu hỏi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiFormCauHoi();
                TaiDanhSachCauHoi(cboLocMonHoc.SelectedValue?.ToString() ?? "ALL", txtTimKiemCauHoi.Text);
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

        private void btnSuaCH_Click(object sender, EventArgs e) {
            if (currentMaCauHoi <= 0)
            {
                MessageBox.Show("Vui lòng chọn một câu hỏi trong danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTraHopLeCauHoi()) return;

            try
            {
                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaCauHoi", currentMaCauHoi),
                    new SqlParameter("@NoiDung", txtNoiDung.Text.Trim()),
                    new SqlParameter("@MaMonHoc", cboMonHoc.SelectedValue.ToString()),
                    new SqlParameter("@DapAnA", txtDapAnA.Text.Trim()),
                    new SqlParameter("@DungA", chkDungA.Checked),
                    new SqlParameter("@DapAnB", txtDapAnB.Text.Trim()),
                    new SqlParameter("@DungB", chkDungB.Checked),
                    new SqlParameter("@DapAnC", txtDapAnC.Text.Trim()),
                    new SqlParameter("@DungC", chkDungC.Checked),
                    new SqlParameter("@DapAnD", txtDapAnD.Text.Trim()),
                    new SqlParameter("@DungD", chkDungD.Checked)
                };

                Database.ExecuteNonQuery("sp_SuaCauHoiVoi4DapAn", p);

                MessageBox.Show("Cập nhật câu hỏi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LamMoiFormCauHoi();
                TaiDanhSachCauHoi(cboLocMonHoc.SelectedValue?.ToString() ?? "ALL", txtTimKiemCauHoi.Text);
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

        private void btnXoaCH_Click(object sender, EventArgs e) {
            if (currentMaCauHoi <= 0)
            {
                MessageBox.Show("Vui lòng chọn một câu hỏi trong danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa câu hỏi có Mã ID [{currentMaCauHoi}] không?\nHành động này sẽ xóa vĩnh viễn câu hỏi cùng 4 phương án trả lời!",
                "Xác nhận xóa câu hỏi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    SqlParameter[] p = new SqlParameter[]
                    {
                        new SqlParameter("@MaCauHoi", currentMaCauHoi)
                    };

                    int rowsAffected = Database.ExecuteNonQuery("sp_XoaCauHoi", p);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa câu hỏi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LamMoiFormCauHoi();
                        TaiDanhSachCauHoi(cboLocMonHoc.SelectedValue?.ToString() ?? "ALL", txtTimKiemCauHoi.Text);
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

        private void btnLamMoiCH_Click(object sender, EventArgs e) {
            LamMoiFormCauHoi();
        }

        #endregion

        #region 5. Hàm tiện ích & Validation

        private void LamMoiFormCauHoi() {
            currentMaCauHoi = 0;
            txtNoiDung.Clear();
            XoaTrangDapAn();
            txtNoiDung.Focus();
        }

        private void XoaTrangDapAn() {
            txtDapAnA.Clear(); chkDungA.Checked = false;
            txtDapAnB.Clear(); chkDungB.Checked = false;
            txtDapAnC.Clear(); chkDungC.Checked = false;
            txtDapAnD.Clear(); chkDungD.Checked = false;
        }

        private bool KiemTraHopLeCauHoi() {
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập Nội dung câu hỏi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoiDung.Focus();
                return false;
            }

            if (cboMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDapAnA.Text) || string.IsNullOrWhiteSpace(txtDapAnB.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnC.Text) || string.IsNullOrWhiteSpace(txtDapAnD.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ nội dung 4 phương án A, B, C, D!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!chkDungA.Checked && !chkDungB.Checked && !chkDungC.Checked && !chkDungD.Checked)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 đáp án đúng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        #endregion

        public void ThucHienThem() => btnThemCH.PerformClick();
        public void ThucHienCapNhat() => btnSuaCH.PerformClick();
        public void ThucHienXoa() => btnXoaCH.PerformClick();
        public void ThucHienLamMoi() => btnLamMoiCH.PerformClick();


    }
}
