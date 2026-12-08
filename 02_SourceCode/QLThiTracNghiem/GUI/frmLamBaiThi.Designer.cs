namespace QLThiTracNghiem.GUI
{
    partial class frmLamBaiThi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && ( components != null ))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnBatDauLamBai = new System.Windows.Forms.Button();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblMonThi = new System.Windows.Forms.Label();
            this.lblThongTinTS = new System.Windows.Forms.Label();
            this.pnlPhanTrang = new System.Windows.Forms.Panel();
            this.btnNopBai = new System.Windows.Forms.Button();
            this.btnTrangSau = new System.Windows.Forms.Button();
            this.lblThongTinTrang = new System.Windows.Forms.Label();
            this.btnTrangTruoc = new System.Windows.Forms.Button();
            this.flpDanhSachCauHoi = new System.Windows.Forms.FlowLayoutPanel();
            this.flpDanhSachCauHoiPage = new System.Windows.Forms.FlowLayoutPanel();
            this.timerDemNguoc = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlPhanTrang.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(( (int) ( ( (byte) ( 30 ) ) ) ), ( (int) ( ( (byte) ( 41 ) ) ) ), ( (int) ( ( (byte) ( 59 ) ) ) ));
            this.pnlHeader.Controls.Add(this.btnBatDauLamBai);
            this.pnlHeader.Controls.Add(this.lblTimer);
            this.pnlHeader.Controls.Add(this.lblMonThi);
            this.pnlHeader.Controls.Add(this.lblThongTinTS);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnBatDauLamBai
            // 
            this.btnBatDauLamBai.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBatDauLamBai.BackColor = System.Drawing.Color.FromArgb(( (int) ( ( (byte) ( 40 ) ) ) ), ( (int) ( ( (byte) ( 167 ) ) ) ), ( (int) ( ( (byte) ( 69 ) ) ) ));
            this.btnBatDauLamBai.FlatAppearance.BorderSize = 0;
            this.btnBatDauLamBai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatDauLamBai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBatDauLamBai.ForeColor = System.Drawing.Color.White;
            this.btnBatDauLamBai.Location = new System.Drawing.Point(640, 13);
            this.btnBatDauLamBai.Name = "btnBatDauLamBai";
            this.btnBatDauLamBai.Size = new System.Drawing.Size(150, 35);
            this.btnBatDauLamBai.TabIndex = 3;
            this.btnBatDauLamBai.Text = "BẮT ĐẦU LÀM BÀI";
            this.btnBatDauLamBai.UseVisualStyleBackColor = false;
            this.btnBatDauLamBai.Click += new System.EventHandler(this.btnBatDauLamBai_Click);
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = ( (System.Windows.Forms.AnchorStyles) ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( (byte) ( 0 ) ));
            this.lblTimer.ForeColor = System.Drawing.Color.Yellow;
            this.lblTimer.Location = new System.Drawing.Point(995, 14);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(167, 30);
            this.lblTimer.TabIndex = 2;
            this.lblTimer.Text = "Thời gian: 15:00";
            // 
            // lblMonThi
            // 
            this.lblMonThi.AutoSize = true;
            this.lblMonThi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMonThi.ForeColor = System.Drawing.Color.White;
            this.lblMonThi.Location = new System.Drawing.Point(380, 20);
            this.lblMonThi.Name = "lblMonThi";
            this.lblMonThi.Size = new System.Drawing.Size(68, 20);
            this.lblMonThi.TabIndex = 1;
            this.lblMonThi.Text = "Môn thi: ";
            // 
            // lblThongTinTS
            // 
            this.lblThongTinTS.AutoSize = true;
            this.lblThongTinTS.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTinTS.ForeColor = System.Drawing.Color.White;
            this.lblThongTinTS.Location = new System.Drawing.Point(20, 20);
            this.lblThongTinTS.Name = "lblThongTinTS";
            this.lblThongTinTS.Size = new System.Drawing.Size(73, 20);
            this.lblThongTinTS.TabIndex = 0;
            this.lblThongTinTS.Text = "Thí sinh: ";
            // 
            // pnlPhanTrang
            // 
            this.pnlPhanTrang.BackColor = System.Drawing.Color.FromArgb(( (int) ( ( (byte) ( 241 ) ) ) ), ( (int) ( ( (byte) ( 245 ) ) ) ), ( (int) ( ( (byte) ( 249 ) ) ) ));
            this.pnlPhanTrang.Controls.Add(this.btnNopBai);
            this.pnlPhanTrang.Controls.Add(this.btnTrangSau);
            this.pnlPhanTrang.Controls.Add(this.lblThongTinTrang);
            this.pnlPhanTrang.Controls.Add(this.btnTrangTruoc);
            this.pnlPhanTrang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPhanTrang.Location = new System.Drawing.Point(0, 611);
            this.pnlPhanTrang.Name = "pnlPhanTrang";
            this.pnlPhanTrang.Size = new System.Drawing.Size(1184, 50);
            this.pnlPhanTrang.TabIndex = 1;
            // 
            // btnNopBai
            // 
            this.btnNopBai.Anchor = ( (System.Windows.Forms.AnchorStyles) ( ( System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right ) ) );
            this.btnNopBai.BackColor = System.Drawing.Color.Crimson;
            this.btnNopBai.FlatAppearance.BorderSize = 0;
            this.btnNopBai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNopBai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNopBai.ForeColor = System.Drawing.Color.White;
            this.btnNopBai.Location = new System.Drawing.Point(1022, 8);
            this.btnNopBai.Name = "btnNopBai";
            this.btnNopBai.Size = new System.Drawing.Size(140, 34);
            this.btnNopBai.TabIndex = 3;
            this.btnNopBai.Text = "NỘP BÀI THI";
            this.btnNopBai.UseVisualStyleBackColor = false;
            this.btnNopBai.Click += new System.EventHandler(this.btnNopBai_Click);
            // 
            // btnTrangSau
            // 
            this.btnTrangSau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTrangSau.Location = new System.Drawing.Point(490, 8);
            this.btnTrangSau.Name = "btnTrangSau";
            this.btnTrangSau.Size = new System.Drawing.Size(110, 34);
            this.btnTrangSau.TabIndex = 2;
            this.btnTrangSau.Text = "Trang sau >";
            this.btnTrangSau.UseVisualStyleBackColor = true;
            this.btnTrangSau.Click += new System.EventHandler(this.btnTrangSau_Click);
            // 
            // lblThongTinTrang
            // 
            this.lblThongTinTrang.AutoSize = true;
            this.lblThongTinTrang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThongTinTrang.Location = new System.Drawing.Point(395, 15);
            this.lblThongTinTrang.Name = "lblThongTinTrang";
            this.lblThongTinTrang.Size = new System.Drawing.Size(74, 19);
            this.lblThongTinTrang.TabIndex = 1;
            this.lblThongTinTrang.Text = "Trang 1 / 1";
            // 
            // btnTrangTruoc
            // 
            this.btnTrangTruoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTrangTruoc.Location = new System.Drawing.Point(265, 8);
            this.btnTrangTruoc.Name = "btnTrangTruoc";
            this.btnTrangTruoc.Size = new System.Drawing.Size(110, 34);
            this.btnTrangTruoc.TabIndex = 0;
            this.btnTrangTruoc.Text = "< Trang trước";
            this.btnTrangTruoc.UseVisualStyleBackColor = true;
            this.btnTrangTruoc.Click += new System.EventHandler(this.btnTrangTruoc_Click);
            // 
            // flpDanhSachCauHoi
            // 
            this.flpDanhSachCauHoi.AutoScroll = true;
            this.flpDanhSachCauHoi.BackColor = System.Drawing.Color.FromArgb(( (int) ( ( (byte) ( 248 ) ) ) ), ( (int) ( ( (byte) ( 250 ) ) ) ), ( (int) ( ( (byte) ( 252 ) ) ) ));
            this.flpDanhSachCauHoi.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpDanhSachCauHoi.Location = new System.Drawing.Point(944, 60);
            this.flpDanhSachCauHoi.Name = "flpDanhSachCauHoi";
            this.flpDanhSachCauHoi.Padding = new System.Windows.Forms.Padding(8);
            this.flpDanhSachCauHoi.Size = new System.Drawing.Size(240, 551);
            this.flpDanhSachCauHoi.TabIndex = 2;
            // 
            // flpDanhSachCauHoiPage
            // 
            this.flpDanhSachCauHoiPage.AutoScroll = true;
            this.flpDanhSachCauHoiPage.BackColor = System.Drawing.Color.White;
            this.flpDanhSachCauHoiPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpDanhSachCauHoiPage.Location = new System.Drawing.Point(0, 60);
            this.flpDanhSachCauHoiPage.Name = "flpDanhSachCauHoiPage";
            this.flpDanhSachCauHoiPage.Padding = new System.Windows.Forms.Padding(15);
            this.flpDanhSachCauHoiPage.Size = new System.Drawing.Size(944, 551);
            this.flpDanhSachCauHoiPage.TabIndex = 3;
            // 
            // timerDemNguoc
            // 
            this.timerDemNguoc.Tick += new System.EventHandler(this.timerDemNguoc_Tick);
            // 
            // frmLamBaiThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.flpDanhSachCauHoiPage);
            this.Controls.Add(this.flpDanhSachCauHoi);
            this.Controls.Add(this.pnlPhanTrang);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmLamBaiThi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống làm bài thi trắc nghiệm online";
            this.Load += new System.EventHandler(this.frmLamBaiThi_Load);
            this.Shown += new System.EventHandler(this.frmLamBaiThi_Shown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlPhanTrang.ResumeLayout(false);
            this.pnlPhanTrang.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblThongTinTS;
        private System.Windows.Forms.Label lblMonThi;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Button btnBatDauLamBai;
        private System.Windows.Forms.Panel pnlPhanTrang;
        private System.Windows.Forms.Button btnTrangTruoc;
        private System.Windows.Forms.Label lblThongTinTrang;
        private System.Windows.Forms.Button btnTrangSau;
        private System.Windows.Forms.Button btnNopBai;
        private System.Windows.Forms.FlowLayoutPanel flpDanhSachCauHoi;
        private System.Windows.Forms.FlowLayoutPanel flpDanhSachCauHoiPage;
        private System.Windows.Forms.Timer timerDemNguoc;
    }
}
