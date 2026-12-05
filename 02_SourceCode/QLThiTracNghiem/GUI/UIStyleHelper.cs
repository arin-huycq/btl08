using System.Drawing;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public static class UIStyleHelper
    {
        public static void DinhDangGridHienDai(DataGridView dgv) {
            if (dgv == null) return;

            // 1. Tắt style mặc định của Windows để nhận màu tùy chỉnh
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(226, 232, 240);

            // 2. Ẩn cột mũi tên/chỉ số dòng (RowHeader) bên trái
            dgv.RowHeadersVisible = false;

            // 3. Định dạng tiêu đề cột (Xanh Navy đậm, chữ trắng)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // 4. Định dạng các dòng dữ liệu (xen kẽ màu trắng - xám nhạt)
            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.RowsDefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgv.RowsDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(2, 132, 199); // Xanh Sky Blue khi click chọn
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.RowTemplate.Height = 32;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Đồng bộ định dạng, màu sắc và phím tắt cho bộ 4 nút CRUD
        public static void DinhDangBo4Nut(Button btnThem, Button btnSua, Button btnXoa, Button btnLamMoi) {
            // Nút Thêm mới (Xanh lá) -> Alt + T
            StyleButton(btnThem, Color.FromArgb(16, 185, 129), "&Thêm mới");

            // Nút Cập nhật (Xanh dương) -> Alt + N
            StyleButton(btnSua, Color.FromArgb(2, 132, 199), "Cập &nhật");

            // Nút Xóa bỏ (Đỏ) -> Alt + X
            StyleButton(btnXoa, Color.FromArgb(239, 68, 68), "&Xóa bỏ");

            // Nút Làm mới (Xám Slate) -> Alt + M
            StyleButton(btnLamMoi, Color.FromArgb(100, 116, 139), "Làm &mới");
        }

        // Hàm hỗ trợ định dạng từng nút bấm lẻ
        public static void StyleButton(Button btn, Color backColor, string text = null) {
            if (btn == null) return;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            // Thiết lập kích thước đồng bộ: Rộng = 80px, Cao = 44px
            btn.Size = new Size(80, 44);

            if (!string.IsNullOrEmpty(text))
            {
                btn.Text = text;
            }
        }
    }
}
