using QLThiTracNghiem.BLL;
using QLThiTracNghiem.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class frmLamBaiThi : Form
    {
        // 1. BIẾN LƯU THÔNG TIN NHẬN TỪ FRMCHONMONTHI VÀ CẤU HÌNH ĐỀ THI
        private string maHocSinh;
        private string tenHocSinh;
        private string maMonHoc;
        private string tenMonHoc;
        private int soCauHoiThi = 10;
        private int thoiGianPhutThi = 15;

        private List<CauHoiThiModel> dsCauHoi = new List<CauHoiThiModel>();
        private Button[] listButtonsCauHoi; // Mảng nút chọn câu hỏi bên góc phải
        private int pageSize = 4;           // Phân trang 4 câu / page
        private int currentPage = 1;
        private int totalPages = 1;
        private readonly Guid luotThi = Guid.NewGuid();
        private readonly System.Diagnostics.Stopwatch dongHo = new System.Diagnostics.Stopwatch();
        private bool khoaDapAn;
        private bool daLuu;
        private bool daBatDauLamBai = false;

        // Constructor mặc định cho Visual Studio Designer
        public frmLamBaiThi() {
            InitializeComponent();
        }

        // Constructor chính nhận 6 tham số từ frmChonMonThi
        public frmLamBaiThi(string maHS, string tenHS, string maMon, string tenMon, int soCau, int thoiGianPhut) : this() {
            this.maHocSinh = maHS;
            this.tenHocSinh = tenHS;
            this.maMonHoc = maMon;
            this.tenMonHoc = tenMon;
            this.soCauHoiThi = soCau;
            this.thoiGianPhutThi = thoiGianPhut;

        }

        private void frmLamBaiThi_Load(object sender, EventArgs e) {
            // Gán thông tin Header động
            lblThongTinTS.Text = $"Thí sinh: {tenHocSinh} | Mã HS: {maHocSinh}";
            lblMonThi.Text = $"Môn thi: {tenMonHoc}";
            lblTimer.Text = $"Thời gian: {thoiGianPhutThi:D2}:00";

            // Ban đầu khóa khung làm bài cho đến khi thí sinh bấm nút "Bắt đầu làm bài"
            flpDanhSachCauHoiPage.Enabled = false;
            btnBatDauLamBai.Enabled = false;
            btnNopBai.Enabled = false;
            btnTrangTruoc.Enabled = false;
            btnTrangSau.Enabled = false;

            lblThongTinTrang.Text = "Đang tải đề thi…";
        }

        // 2. TẢI ĐỀ THI TỪ STORED PROCEDURE
        private async void frmLamBaiThi_Shown(object sender, EventArgs e) {
            dsCauHoi.Clear();
            try
            {
                // 1. Gọi tầng BLL để lấy dữ liệu thay vì gọi thẳng Database
                DeThiBLL deThiBLL = new DeThiBLL();
                DataTable dt = await Task.Run(() => deThiBLL.LayBoDeThiNgauNhien(maMonHoc, soCauHoiThi));
                if (IsDisposed || Disposing) return;

                // 2. Chuyển đổi DataTable thành List Model (Giữ nguyên logic của bạn)
                var groupCauHoi = dt.AsEnumerable().GroupBy(r => r.Field<int>("MaCauHoi"));
                foreach (var group in groupCauHoi)
                {
                    CauHoiThiModel q = new CauHoiThiModel
                    {
                        MaCauHoi = group.Key,
                        NoiDung = group.First().Field<string>("NoiDungCauHoi")
                    };

                    foreach (var row in group)
                    {
                        q.DanhSachDapAn.Add(new DapAnModel
                        {
                            MaDapAn = row.Field<int>("MaDapAn"),
                            NoiDungDapAn = row.Field<string>("NoiDungDapAn"),
                            LaDapAnDung = row.Field<bool>("LaDapAnDung")
                        });
                    }
                    dsCauHoi.Add(q);
                }

                // Sinh bộ nút chọn câu hỏi bên góc phải
                if (dsCauHoi.Count != soCauHoiThi)
                    throw new InvalidOperationException($"Môn {tenMonHoc} cần {soCauHoiThi} câu nhưng chỉ lấy được {dsCauHoi.Count} câu hợp lệ.");
                TaoDanhSachNutCauHoi();

                // Hiển thị trước 4 câu của Trang 1
                HienThiTrang(1);
                btnBatDauLamBai.Enabled = true;
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                MessageBox.Show(this, "Lỗi nạp đề thi: " + ex.Message, "Chưa thể bắt đầu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        // 3. TẠO TỰ ĐỘNG BỘ NÚT CHỌN CÂU HỎI Ở CỘT BÊN PHẢI (FLPDANHSACHCAUHOI)
        private void TaoDanhSachNutCauHoi() {
            flpDanhSachCauHoi.Controls.Clear();
            listButtonsCauHoi = new Button[dsCauHoi.Count];

            for (int i = 0; i < dsCauHoi.Count; i++)
            {
                Button btn = new Button();
                btn.Text = ( i + 1 ).ToString();
                btn.Size = new Size(40, 40);
                btn.Margin = new Padding(3);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                btn.Tag = i; // Lưu vị trí index (0 -> N-1)

                btn.Click += (s, e) =>
                {
                    if (!daBatDauLamBai) return;

                    Button btnClicked = s as Button;
                    int index = (int) btnClicked.Tag;

                    // Công thức nhảy trang: TargetPage = (index / pageSize) + 1
                    int targetPage = ( index / pageSize ) + 1;
                    HienThiTrang(targetPage);
                };

                listButtonsCauHoi[i] = btn;
                flpDanhSachCauHoi.Controls.Add(btn);
            }

            CapNhatMauTatCaNutCauHoi();
        }

        // 4. CẬP NHẬT MÀU NÚT THEO TRẠNG THÁI LÀM BÀI
        private void CapNhatMauTatCaNutCauHoi() {
            if (listButtonsCauHoi == null) return;

            int startIndexCurrentPage = ( currentPage - 1 ) * pageSize;
            int endIndexCurrentPage = startIndexCurrentPage + pageSize - 1;

            for (int i = 0; i < dsCauHoi.Count; i++)
            {
                Button btn = listButtonsCauHoi[i];
                bool daTraLoi = dsCauHoi[i].MaDapAnDaChon.Count > 0;

                // Viền xanh dương đánh dấu các câu trên trang hiện tại
                if (i >= startIndexCurrentPage && i <= endIndexCurrentPage)
                {
                    btn.FlatAppearance.BorderColor = Color.Blue;
                    btn.FlatAppearance.BorderSize = 2;
                }
                else
                {
                    btn.FlatAppearance.BorderColor = Color.LightGray;
                    btn.FlatAppearance.BorderSize = 1;
                }

                // Xanh lá = Đã làm | Xám nhạt = Chưa làm
                if (daTraLoi)
                {
                    btn.BackColor = Color.FromArgb(40, 167, 69);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(241, 245, 249);
                    btn.ForeColor = Color.Black;
                }
            }
        }

        // 5. HIỂN THỊ 4 CÂU HỎI TRÊN CẢNH PHÂN TRANG
        private void HienThiTrang(int page) {
            currentPage = page;
            while (flpDanhSachCauHoiPage.Controls.Count > 0)
                flpDanhSachCauHoiPage.Controls[0].Dispose();

            if (dsCauHoi == null || dsCauHoi.Count == 0) return;

            totalPages = (int) Math.Ceiling((double) dsCauHoi.Count / pageSize);
            lblThongTinTrang.Text = $"Trang {currentPage} / {totalPages}";

            int startIndex = ( currentPage - 1 ) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, dsCauHoi.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                var q = dsCauHoi[i];

                GroupBox gb = new GroupBox();
                gb.Text = $"Câu {i + 1}:";
                gb.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                gb.Width = flpDanhSachCauHoiPage.Width - 35;
                gb.AutoSize = true;
                gb.Margin = new Padding(5, 5, 5, 15);

                Label lblNoiDung = new Label();
                lblNoiDung.Text = q.NoiDung;
                lblNoiDung.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                lblNoiDung.AutoSize = true;
                lblNoiDung.MaximumSize = new Size(gb.Width - 30, 0);
                lblNoiDung.Location = new Point(15, 25);
                gb.Controls.Add(lblNoiDung);

                int currentY = lblNoiDung.Bottom + 12;

                char labelChar = 'A';
                foreach (var da in q.DanhSachDapAn)
                {
                    CheckBox chk = new CheckBox();
                    chk.Text = $"{labelChar}. {da.NoiDungDapAn}";
                    chk.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                    chk.AutoSize = true;
                    chk.MaximumSize = new Size(gb.Width - 40, 0);
                    chk.Location = new Point(25, currentY);
                    chk.Tag = da.MaDapAn;

                    if (q.MaDapAnDaChon.Contains(da.MaDapAn))
                    {
                        chk.Checked = true;
                    }

                    chk.CheckedChanged += (s, e) =>
                    {
                        CheckBox chkClicked = s as CheckBox;
                        int maDA = (int) chkClicked.Tag;

                        if (chkClicked.Checked)
                        {
                            if (!q.MaDapAnDaChon.Contains(maDA))
                                q.MaDapAnDaChon.Add(maDA);
                        }
                        else
                        {
                            q.MaDapAnDaChon.Remove(maDA);
                        }

                        CapNhatMauTatCaNutCauHoi();
                    };

                    gb.Controls.Add(chk);
                    currentY += chk.Height + 8;
                    labelChar++;
                }

                flpDanhSachCauHoiPage.Controls.Add(gb);
            }

            flpDanhSachCauHoiPage.AutoScrollPosition = new Point(0, 0);

            if (daBatDauLamBai)
            {
                btnTrangTruoc.Enabled = ( currentPage > 1 );
                btnTrangSau.Enabled = ( currentPage < totalPages );
            }

            CapNhatMauTatCaNutCauHoi();
        }

        // 6. XỬ LÝ NÚT BẮT ĐẦU VÀ ĐỒNG HỒ ĐẾM NGƯỢC
        private void btnBatDauLamBai_Click(object sender, EventArgs e) {
            daBatDauLamBai = true;
            btnBatDauLamBai.Visible = false;

            flpDanhSachCauHoiPage.Enabled = true;
            btnNopBai.Enabled = true;
            btnTrangTruoc.Enabled = ( currentPage > 1 );
            btnTrangSau.Enabled = ( currentPage < totalPages );

            timerDemNguoc.Interval = 1000;
            dongHo.Start();
            timerDemNguoc.Start();
        }

        private void timerDemNguoc_Tick(object sender, EventArgs e) {
            var conLai = TimeSpan.FromMinutes(thoiGianPhutThi) - dongHo.Elapsed;
            long giay = Math.Max(0L, (long)Math.Ceiling(conLai.TotalSeconds));
            lblTimer.Text = $"Thời gian: {giay / 60:D2}:{giay % 60:D2}";
            if (giay <= 60) lblTimer.ForeColor = Color.Red;
            if (giay == 0) ThucHienNopBai();
        }

        // 7. ĐIỀU HƯỚNG TRANG & NỘP BÀI
        private void btnTrangTruoc_Click(object sender, EventArgs e) {
            if (currentPage > 1) HienThiTrang(currentPage - 1);
        }

        private void btnTrangSau_Click(object sender, EventArgs e) {
            if (currentPage < totalPages) HienThiTrang(currentPage + 1);
        }

        private void btnNopBai_Click(object sender, EventArgs e) {
            if (!khoaDapAn)
            {
                timerDemNguoc.Stop();
                var confirm = MessageBox.Show(this, "Bạn có chắc chắn muốn nộp bài thi ngay bây giờ?",
                    "Xác nhận nộp bài", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes && dongHo.Elapsed < TimeSpan.FromMinutes(thoiGianPhutThi))
                {
                    timerDemNguoc.Start();
                    return;
                }
            }
            ThucHienNopBai();
        }

        private void ThucHienNopBai()
        {
            if (daLuu || !btnNopBai.Enabled) return;
            timerDemNguoc.Stop();
            khoaDapAn = true;
            daBatDauLamBai = false;
            flpDanhSachCauHoiPage.Enabled = false;
            btnNopBai.Enabled = btnTrangTruoc.Enabled = btnTrangSau.Enabled = false;

            var bll = new DeThiBLL();
            bll.ChamDiemBaiThi(dsCauHoi, out int soDung, out double diem);
            try
            {
                bll.LuuKetQuaThi(luotThi, maHocSinh, maMonHoc, diem, dsCauHoi);
                daLuu = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Chưa xác nhận được kết quả. Bấm Nộp bài để thử lại.\n" + ex.Message,
                    "Lỗi lưu bài", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnNopBai.Enabled = true;
                return;
            }

            MessageBox.Show(this, $"Môn thi: {tenMonHoc}\nSố câu trả lời đúng: {soDung}/{dsCauHoi.Count}\nĐiểm: {diem}/10",
                "Kết quả bài thi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (dongHo.IsRunning && !daLuu && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Hãy nộp bài trước khi đóng cửa sổ.", "Đang làm bài thi");
            }
        }
    }
}
