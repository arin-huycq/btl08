using QLThiTracNghiem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class ucBaoCao : UserControl
    {
        private bool _isLoaded = false;

        public ucBaoCao() {
            InitializeComponent();
            dgvKetQuaBaoCao.ReadOnly = true;
            dgvKetQuaBaoCao.AllowUserToAddRows = false;
            dgvKetQuaBaoCao.AllowUserToDeleteRows = false;
            txtMaHocSinh.MaxLength = 100;
        }

        #region 1. Khởi tạo & Nạp dữ liệu bộ lọc

        private void ucBaoCao_Load(object sender, EventArgs e) {
            // Bỏ qua kết nối CSDL khi mở giao diện thiết kế Visual Studio
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            if (!_isLoaded)
            {
                LoadData();
                _isLoaded = cboLop.DataSource != null && cboMon.DataSource != null;
                if (_isLoaded) TraCuuKetQuaThi();
            }
            ApplyModernStyleBaoCao();
        }

        // Hàm public cho phép Form chính hoặc các module khác kích hoạt nạp lại bộ lọc
        public void LoadData() {
            TaiDanhSachBoLocBaoCao();
        }

        private void ApplyModernStyleBaoCao() {
            // 1. Styling DataGridView danh sách kết quả
            UIStyleHelper.DinhDangGridHienDai(dgvKetQuaBaoCao);

            // 2. Styling 2 nút bấm thao tác
            UIStyleHelper.StyleButton(btnInBaoCao, Color.FromArgb(16, 185, 129), "&In báo cáo");

            // Ép kích thước chuẩn 100x40 cho nút báo cáo
            btnInBaoCao.Size = new Size(110, 36);

            // 3. Tùy chỉnh Font chữ các ô nhập liệu bộ lọc
            cboLop.Font = new Font("Segoe UI", 9.5f);
            cboMon.Font = new Font("Segoe UI", 9.5f);
            txtMaHocSinh.Font = new Font("Segoe UI", 9.5f);
        }

        private void TaiDanhSachBoLocBaoCao() {
            try
            {
                // 1. Nạp danh sách Môn học vào cboMonTabBaoCao (kèm lựa chọn "-- Tất cả các môn --")
                DataTable dtMon = Database.ExecuteQuery("sp_LayDanhSachMonHoc");
                DataRow drMon = dtMon.NewRow();
                drMon["MaMonHoc"] = "ALL";
                drMon["TenMonHoc"] = "-- Tất cả các môn --";
                dtMon.Rows.InsertAt(drMon, 0);

                cboMon.DisplayMember = "TenMonHoc";
                cboMon.ValueMember = "MaMonHoc";
                cboMon.DataSource = dtMon;

                // 2. Nạp danh sách Lớp vào cboLopTabBaoCao (kèm lựa chọn "-- Tất cả các lớp --")
                DataTable dtLop = Database.ExecuteQuery("sp_LayDanhSachLop");
                DataRow drLop = dtLop.NewRow();
                drLop["MaLop"] = "ALL";
                drLop["TenLop"] = "-- Tất cả các lớp --";
                dtLop.Rows.InsertAt(drLop, 0);

                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "MaLop";
                cboLop.DataSource = dtLop;

                CapNhatTrangThaiBoLoc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bộ lọc báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 2. Sự kiện Chuyển đổi Chế độ lọc (Radio Buttons & ComboBoxes)

        // Sự kiện khi chọn "Xem theo lớp"
        private void rdoTheoLop_CheckedChanged(object sender, EventArgs e) {
            // Chỉ thực thi khi RadioButton được tích chọn
            if (_isLoaded && rdoTheoLop.Checked)
            {
                CapNhatTrangThaiBoLoc();
                TraCuuKetQuaThi(); // Tải lại danh sách báo cáo theo Lớp
            }
        }

        // Sự kiện khi chọn "Xem theo học sinh"
        private void rdoTheoHocSinh_CheckedChanged(object sender, EventArgs e) {
            // Chỉ thực thi khi RadioButton được tích chọn
            if (_isLoaded && rdoTheoHocSinh.Checked)
            {
                CapNhatTrangThaiBoLoc();
                TraCuuKetQuaThi(); // Tải lại danh sách báo cáo kết hợp Mã học sinh
            }
        }

        private void CapNhatTrangThaiBoLoc() {
            bool laTheoHocSinh = rdoTheoHocSinh.Checked;

            // Chỉ có ô nhập Mã học sinh mới cần đóng/mở theo trạng thái RadioButton
            txtMaHocSinh.Enabled = laTheoHocSinh;

            if (laTheoHocSinh)
            {
                txtMaHocSinh.Focus();
            }
            else
            {
                txtMaHocSinh.Clear();
            }
        }

        private void cboChonTheoLop_SelectedIndexChanged(object sender, EventArgs e) {
            if (_isLoaded) TraCuuKetQuaThi();
        }

        private void cboMonHocBaoCao_SelectedIndexChanged(object sender, EventArgs e) {
            if (_isLoaded) TraCuuKetQuaThi();
        }

        #endregion

        #region 3. Xem kết quả & Thống kê dữ liệu

        private void btnXemKetQua_Click(object sender, EventArgs e) {
            TraCuuKetQuaThi();
        }

        private void txtMaHSBaoCao_TextChanged(object sender, EventArgs e) {
            if (_isLoaded && rdoTheoHocSinh.Checked)
            {
                TraCuuKetQuaThi();
            }
        }

        private void TraCuuKetQuaThi() {
            try
            {
                // 1. Môn học luôn luôn lấy giá trị đang chọn trên ComboBox (hoặc "ALL")
                string maMon = cboMon.SelectedValue?.ToString() ?? "ALL";

                // 2. Lớp học luôn lấy giá trị đang chọn trên ComboBox (hoặc "ALL") ở CẢ 2 CHẾ ĐỘ
                string maLop = cboLop.SelectedValue?.ToString() ?? "ALL";

                // 3. Từ khóa: Nếu chọn "Xem theo học sinh" thì lấy chuỗi tìm kiếm, ngược lại để rỗng ""
                string tuKhoa = rdoTheoHocSinh.Checked ? txtMaHocSinh.Text.Trim() : "";

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@MaMonHoc", maMon),
                    new SqlParameter("@MaLop", maLop),
                    new SqlParameter("@TuKhoa", tuKhoa)
                };

                DataTable dtKetQua = Database.ExecuteQuery("sp_ThongKeKetQua", p);

                dtKetQua.TableName = "dtKetQuaThi";
                dgvKetQuaBaoCao.DataSource = dtKetQua;
                DinhDangHeaderGridBaoCao();
                TinhToanThongKeNhanh(dtKetQua);
            }
            catch (Exception ex)
            {
                dgvKetQuaBaoCao.DataSource = null;
                TinhToanThongKeNhanh(null);
                MessageBox.Show("Lỗi tải danh sách kết quả thi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhToanThongKeNhanh(DataTable dt) {
            if (dt == null || dt.Rows.Count == 0)
            {
                lblTongSoLuotThi.Text = "• Tổng lượt thi: 0";
                lblDiemTrungBinh.Text = "• Điểm TB: 0.0";
                lblTyLeDat.Text = "• Tỷ lệ Đạt (>=5): 0%";
                return;
            }

            int tongLuot = dt.Rows.Count;

            var dsDiem = dt.AsEnumerable()
                           .Where(r => r["DiemSo"] != DBNull.Value)
                           .Select(r => Convert.ToDouble(r["DiemSo"]))
                           .ToList();

            double diemTB = dsDiem.Count > 0 ? Math.Round(dsDiem.Average(), 2) : 0;
            int soLuotDat = dsDiem.Count(d => d >= 5.0);
            double tyLeDat = Math.Round((double) soLuotDat / tongLuot * 100, 1);

            lblTongSoLuotThi.Text = $"• Tổng lượt thi: {tongLuot}";
            lblDiemTrungBinh.Text = $"• Điểm TB: {diemTB}";
            lblTyLeDat.Text = $"• Tỷ lệ Đạt (>=5): {soLuotDat}/{tongLuot} ({tyLeDat}%)";
        }

        private void DinhDangHeaderGridBaoCao() {
            if (dgvKetQuaBaoCao.Columns["MaNguoiDung"] != null) dgvKetQuaBaoCao.Columns["MaNguoiDung"].HeaderText = "Mã HS";
            if (dgvKetQuaBaoCao.Columns["HoTen"] != null) dgvKetQuaBaoCao.Columns["HoTen"].HeaderText = "Họ và tên";
            if (dgvKetQuaBaoCao.Columns["TenLop"] != null) dgvKetQuaBaoCao.Columns["TenLop"].HeaderText = "Lớp";
            if (dgvKetQuaBaoCao.Columns["TenMonHoc"] != null) dgvKetQuaBaoCao.Columns["TenMonHoc"].HeaderText = "Môn thi";
            if (dgvKetQuaBaoCao.Columns["NgayGioThi"] != null) dgvKetQuaBaoCao.Columns["NgayGioThi"].HeaderText = "Ngày giờ thi";
            if (dgvKetQuaBaoCao.Columns["DiemSo"] != null) dgvKetQuaBaoCao.Columns["DiemSo"].HeaderText = "Điểm số";
            if (dgvKetQuaBaoCao.Columns["MaBaiThi"] != null) dgvKetQuaBaoCao.Columns["MaBaiThi"].Visible = false;
        }

        #endregion

        #region 4. Xuất Báo cáo (Crystal Report)

        private void btnInReport_Click(object sender, EventArgs e) {
            try
            {
                var dtKetQua = dgvKetQuaBaoCao.DataSource as DataTable;
                // 3. Kiểm tra nếu không có dữ liệu mới thông báo
                if (dtKetQua == null || dtKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu kết quả thi phù hợp để xuất báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 4. Đổ dữ liệu vào Crystal Report và mở Form xem báo cáo
                using (var rpt = new Reports.rptKetQuaThi())
                {
                    rpt.SetDataSource(dtKetQua);
                    using (var viewer = new frmBaoCaoViewer(rpt))
                        viewer.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void gbTongQuan_Enter(object sender, EventArgs e) {

        }
    }
}
