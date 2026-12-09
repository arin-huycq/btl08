namespace QLThiTracNghiem.GUI
{
    partial class frmChonMonThi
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblXinChao = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbThongTinKyThi = new System.Windows.Forms.GroupBox();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnVaoThi = new System.Windows.Forms.Button();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSoCauHoi = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.gbThongTinKyThi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.lblXinChao);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(604, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblXinChao
            // 
            this.lblXinChao.AutoSize = true;
            this.lblXinChao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXinChao.ForeColor = System.Drawing.Color.White;
            this.lblXinChao.Location = new System.Drawing.Point(14, 31);
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(241, 17);
            this.lblXinChao.TabIndex = 2;
            this.lblXinChao.Text = "Xin chào thí sinh: Nguyễn Văn A (HS001)";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(206, 13);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "HỆ THỐNG THI TRẮC NGHIỆM ONLINE";
            // 
            // gbThongTinKyThi
            // 
            this.gbThongTinKyThi.Controls.Add(this.btnDangXuat);
            this.gbThongTinKyThi.Controls.Add(this.btnVaoThi);
            this.gbThongTinKyThi.Controls.Add(this.cboMonHoc);
            this.gbThongTinKyThi.Controls.Add(this.lblThoiGian);
            this.gbThongTinKyThi.Controls.Add(this.label1);
            this.gbThongTinKyThi.Controls.Add(this.lblSoCauHoi);
            this.gbThongTinKyThi.Location = new System.Drawing.Point(29, 66);
            this.gbThongTinKyThi.Name = "gbThongTinKyThi";
            this.gbThongTinKyThi.Size = new System.Drawing.Size(544, 309);
            this.gbThongTinKyThi.TabIndex = 1;
            this.gbThongTinKyThi.TabStop = false;
            this.gbThongTinKyThi.Text = "Thông tin bài thi";
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.LightGray;
            this.btnDangXuat.Location = new System.Drawing.Point(298, 206);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(153, 39);
            this.btnDangXuat.TabIndex = 9;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnVaoThi
            // 
            this.btnVaoThi.BackColor = System.Drawing.Color.Crimson;
            this.btnVaoThi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVaoThi.ForeColor = System.Drawing.Color.White;
            this.btnVaoThi.Location = new System.Drawing.Point(50, 206);
            this.btnVaoThi.Name = "btnVaoThi";
            this.btnVaoThi.Size = new System.Drawing.Size(139, 39);
            this.btnVaoThi.TabIndex = 8;
            this.btnVaoThi.Text = "Vào làm bài thi";
            this.btnVaoThi.UseVisualStyleBackColor = false;
            this.btnVaoThi.Click += new System.EventHandler(this.btnVaoThi_Click);
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(150, 39);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(301, 28);
            this.cboMonHoc.TabIndex = 7;
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGian.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblThoiGian.Location = new System.Drawing.Point(42, 122);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(112, 17);
            this.lblThoiGian.TabIndex = 5;
            this.lblThoiGian.Text = "Thời gian làm bài:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Chọn môn thi :";
            // 
            // lblSoCauHoi
            // 
            this.lblSoCauHoi.AutoSize = true;
            this.lblSoCauHoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoCauHoi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSoCauHoi.Location = new System.Drawing.Point(40, 86);
            this.lblSoCauHoi.Name = "lblSoCauHoi";
            this.lblSoCauHoi.Size = new System.Drawing.Size(110, 17);
            this.lblSoCauHoi.TabIndex = 3;
            this.lblSoCauHoi.Text = "Số lượng câu hỏi:";
            // 
            // frmChonMonThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(604, 411);
            this.Controls.Add(this.gbThongTinKyThi);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmChonMonThi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG THI TRẮC NGHIỆM ONLINE";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.gbThongTinKyThi.ResumeLayout(false);
            this.gbThongTinKyThi.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.GroupBox gbThongTinKyThi;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblThoiGian;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSoCauHoi;
        private System.Windows.Forms.Button btnVaoThi;
        private System.Windows.Forms.Button btnDangXuat;
    }
}
