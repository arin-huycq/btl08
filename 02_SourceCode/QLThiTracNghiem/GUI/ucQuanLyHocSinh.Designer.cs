namespace QLThiTracNghiem.GUI
{
    partial class ucQuanLyHocSinh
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucQuanLyHocSinh));
            this.cboLocLop = new System.Windows.Forms.ComboBox();
            this.dgvHocSinh = new System.Windows.Forms.DataGridView();
            this.gbThongTinHS = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoaHS = new System.Windows.Forms.Button();
            this.btnSuaHS = new System.Windows.Forms.Button();
            this.btnThemHS = new System.Windows.Forms.Button();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.rdoNu = new System.Windows.Forms.RadioButton();
            this.rdoNam = new System.Windows.Forms.RadioButton();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtMaHS = new System.Windows.Forms.TextBox();
            this.lblLopHoc = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.lblTenHS = new System.Windows.Forms.Label();
            this.lblMaHS = new System.Windows.Forms.Label();
            this.panelSearchHocSinh = new System.Windows.Forms.Panel();
            this.txtTimKiemHocSinh = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblLocTheoLop = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).BeginInit();
            this.gbThongTinHS.SuspendLayout();
            this.panelSearchHocSinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // cboLocLop
            // 
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.FormattingEnabled = true;
            this.cboLocLop.Location = new System.Drawing.Point(561, 14);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(130, 21);
            this.cboLocLop.TabIndex = 6;
            this.cboLocLop.SelectedIndexChanged += new System.EventHandler(this.cboLocLop_SelectedIndexChanged);
            // 
            // dgvHocSinh
            // 
            this.dgvHocSinh.AllowUserToAddRows = false;
            this.dgvHocSinh.AllowUserToDeleteRows = false;
            this.dgvHocSinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHocSinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHocSinh.BackgroundColor = System.Drawing.Color.White;
            this.dgvHocSinh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHocSinh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHocSinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHocSinh.EnableHeadersVisualStyles = false;
            this.dgvHocSinh.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvHocSinh.Location = new System.Drawing.Point(474, 48);
            this.dgvHocSinh.Name = "dgvHocSinh";
            this.dgvHocSinh.ReadOnly = true;
            this.dgvHocSinh.Size = new System.Drawing.Size(593, 529);
            this.dgvHocSinh.TabIndex = 4;
            this.dgvHocSinh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHocSinh_CellClick);
            // 
            // gbThongTinHS
            // 
            this.gbThongTinHS.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gbThongTinHS.Controls.Add(this.btnLamMoi);
            this.gbThongTinHS.Controls.Add(this.btnXoaHS);
            this.gbThongTinHS.Controls.Add(this.btnSuaHS);
            this.gbThongTinHS.Controls.Add(this.btnThemHS);
            this.gbThongTinHS.Controls.Add(this.txtMatKhau);
            this.gbThongTinHS.Controls.Add(this.lblMatKhau);
            this.gbThongTinHS.Controls.Add(this.rdoNu);
            this.gbThongTinHS.Controls.Add(this.rdoNam);
            this.gbThongTinHS.Controls.Add(this.cboLop);
            this.gbThongTinHS.Controls.Add(this.dtpNgaySinh);
            this.gbThongTinHS.Controls.Add(this.txtHoTen);
            this.gbThongTinHS.Controls.Add(this.txtMaHS);
            this.gbThongTinHS.Controls.Add(this.lblLopHoc);
            this.gbThongTinHS.Controls.Add(this.lblGioiTinh);
            this.gbThongTinHS.Controls.Add(this.lblNgaySinh);
            this.gbThongTinHS.Controls.Add(this.lblTenHS);
            this.gbThongTinHS.Controls.Add(this.lblMaHS);
            this.gbThongTinHS.Location = new System.Drawing.Point(17, 14);
            this.gbThongTinHS.Name = "gbThongTinHS";
            this.gbThongTinHS.Size = new System.Drawing.Size(430, 566);
            this.gbThongTinHS.TabIndex = 3;
            this.gbThongTinHS.TabStop = false;
            this.gbThongTinHS.Text = "Thông tin Học sinh";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.Location = new System.Drawing.Point(333, 278);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(80, 44);
            this.btnLamMoi.TabIndex = 22;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnXoaHS
            // 
            this.btnXoaHS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnXoaHS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaHS.FlatAppearance.BorderSize = 0;
            this.btnXoaHS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaHS.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaHS.Location = new System.Drawing.Point(230, 278);
            this.btnXoaHS.Name = "btnXoaHS";
            this.btnXoaHS.Size = new System.Drawing.Size(80, 44);
            this.btnXoaHS.TabIndex = 21;
            this.btnXoaHS.Text = "Xóa bỏ";
            this.btnXoaHS.UseVisualStyleBackColor = false;
            // 
            // btnSuaHS
            // 
            this.btnSuaHS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnSuaHS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaHS.FlatAppearance.BorderSize = 0;
            this.btnSuaHS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaHS.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaHS.Location = new System.Drawing.Point(127, 278);
            this.btnSuaHS.Name = "btnSuaHS";
            this.btnSuaHS.Size = new System.Drawing.Size(80, 44);
            this.btnSuaHS.TabIndex = 20;
            this.btnSuaHS.Text = "Cập nhập";
            this.btnSuaHS.UseVisualStyleBackColor = false;
            // 
            // btnThemHS
            // 
            this.btnThemHS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnThemHS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemHS.FlatAppearance.BorderSize = 0;
            this.btnThemHS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemHS.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemHS.Location = new System.Drawing.Point(24, 278);
            this.btnThemHS.Name = "btnThemHS";
            this.btnThemHS.Size = new System.Drawing.Size(80, 44);
            this.btnThemHS.TabIndex = 19;
            this.btnThemHS.Text = "Thêm mới ";
            this.btnThemHS.UseVisualStyleBackColor = false;
            this.btnThemHS.Click += new System.EventHandler(this.btnThemHS_Click);
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.Location = new System.Drawing.Point(188, 79);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(225, 25);
            this.txtMatKhau.TabIndex = 18;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(28, 79);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(52, 13);
            this.lblMatKhau.TabIndex = 17;
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // rdoNu
            // 
            this.rdoNu.AutoSize = true;
            this.rdoNu.Location = new System.Drawing.Point(270, 129);
            this.rdoNu.Name = "rdoNu";
            this.rdoNu.Size = new System.Drawing.Size(39, 17);
            this.rdoNu.TabIndex = 16;
            this.rdoNu.Text = "Nữ";
            this.rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            this.rdoNam.AutoSize = true;
            this.rdoNam.Checked = true;
            this.rdoNam.Location = new System.Drawing.Point(217, 129);
            this.rdoNam.Name = "rdoNam";
            this.rdoNam.Size = new System.Drawing.Size(47, 17);
            this.rdoNam.TabIndex = 15;
            this.rdoNam.TabStop = true;
            this.rdoNam.Text = "Nam";
            this.rdoNam.UseVisualStyleBackColor = true;
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            this.cboLop.Location = new System.Drawing.Point(188, 158);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(121, 21);
            this.cboLop.TabIndex = 13;
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(188, 105);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(225, 20);
            this.dtpNgaySinh.TabIndex = 10;
            // 
            // txtHoTen
            // 
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHoTen.Location = new System.Drawing.Point(188, 50);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(225, 25);
            this.txtHoTen.TabIndex = 9;
            // 
            // txtMaHS
            // 
            this.txtMaHS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaHS.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaHS.Location = new System.Drawing.Point(188, 18);
            this.txtMaHS.Name = "txtMaHS";
            this.txtMaHS.Size = new System.Drawing.Size(225, 25);
            this.txtMaHS.TabIndex = 8;
            // 
            // lblLopHoc
            // 
            this.lblLopHoc.AutoSize = true;
            this.lblLopHoc.Location = new System.Drawing.Point(28, 158);
            this.lblLopHoc.Name = "lblLopHoc";
            this.lblLopHoc.Size = new System.Drawing.Size(46, 13);
            this.lblLopHoc.TabIndex = 4;
            this.lblLopHoc.Text = "Lớp học";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(28, 133);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(47, 13);
            this.lblGioiTinh.TabIndex = 3;
            this.lblGioiTinh.Text = "Giới tính";
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(28, 106);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(54, 13);
            this.lblNgaySinh.TabIndex = 2;
            this.lblNgaySinh.Text = "Ngày sinh";
            // 
            // lblTenHS
            // 
            this.lblTenHS.AutoSize = true;
            this.lblTenHS.Location = new System.Drawing.Point(28, 53);
            this.lblTenHS.Name = "lblTenHS";
            this.lblTenHS.Size = new System.Drawing.Size(69, 13);
            this.lblTenHS.TabIndex = 1;
            this.lblTenHS.Text = "Tên học sinh";
            // 
            // lblMaHS
            // 
            this.lblMaHS.AutoSize = true;
            this.lblMaHS.Location = new System.Drawing.Point(28, 26);
            this.lblMaHS.Name = "lblMaHS";
            this.lblMaHS.Size = new System.Drawing.Size(65, 13);
            this.lblMaHS.TabIndex = 0;
            this.lblMaHS.Text = "Mã học sinh";
            // 
            // panelSearchHocSinh
            // 
            this.panelSearchHocSinh.BackColor = System.Drawing.Color.White;
            this.panelSearchHocSinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSearchHocSinh.Controls.Add(this.txtTimKiemHocSinh);
            this.panelSearchHocSinh.Controls.Add(this.pictureBox2);
            this.panelSearchHocSinh.Location = new System.Drawing.Point(697, 14);
            this.panelSearchHocSinh.Name = "panelSearchHocSinh";
            this.panelSearchHocSinh.Size = new System.Drawing.Size(250, 21);
            this.panelSearchHocSinh.TabIndex = 7;
            // 
            // txtTimKiemHocSinh
            // 
            this.txtTimKiemHocSinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiemHocSinh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiemHocSinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtTimKiemHocSinh.Location = new System.Drawing.Point(24, 0);
            this.txtTimKiemHocSinh.Margin = new System.Windows.Forms.Padding(0);
            this.txtTimKiemHocSinh.Multiline = true;
            this.txtTimKiemHocSinh.Name = "txtTimKiemHocSinh";
            this.txtTimKiemHocSinh.Size = new System.Drawing.Size(224, 19);
            this.txtTimKiemHocSinh.TabIndex = 1;
            this.txtTimKiemHocSinh.TextChanged += new System.EventHandler(this.txtTimKiemHocSinh_TextChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(24, 19);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // lblLocTheoLop
            // 
            this.lblLocTheoLop.AutoSize = true;
            this.lblLocTheoLop.Location = new System.Drawing.Point(474, 14);
            this.lblLocTheoLop.Name = "lblLocTheoLop";
            this.lblLocTheoLop.Size = new System.Drawing.Size(69, 13);
            this.lblLocTheoLop.TabIndex = 8;
            this.lblLocTheoLop.Text = "Lọc theo lớp:";
            // 
            // ucQuanLyHocSinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblLocTheoLop);
            this.Controls.Add(this.panelSearchHocSinh);
            this.Controls.Add(this.cboLocLop);
            this.Controls.Add(this.dgvHocSinh);
            this.Controls.Add(this.gbThongTinHS);
            this.Name = "ucQuanLyHocSinh";
            this.Size = new System.Drawing.Size(1070, 580);
            this.Load += new System.EventHandler(this.ucQuanLyHocSinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).EndInit();
            this.gbThongTinHS.ResumeLayout(false);
            this.gbThongTinHS.PerformLayout();
            this.panelSearchHocSinh.ResumeLayout(false);
            this.panelSearchHocSinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboLocLop;
        private System.Windows.Forms.DataGridView dgvHocSinh;
        private System.Windows.Forms.GroupBox gbThongTinHS;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoaHS;
        private System.Windows.Forms.Button btnSuaHS;
        private System.Windows.Forms.Button btnThemHS;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.RadioButton rdoNu;
        private System.Windows.Forms.RadioButton rdoNam;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtMaHS;
        private System.Windows.Forms.Label lblLopHoc;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblTenHS;
        private System.Windows.Forms.Label lblMaHS;
        private System.Windows.Forms.Panel panelSearchHocSinh;
        private System.Windows.Forms.TextBox txtTimKiemHocSinh;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblLocTheoLop;
    }
}
