namespace QLThiTracNghiem.GUI
{
    partial class ucBaoCao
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
            this.gbTongQuan = new System.Windows.Forms.GroupBox();
            this.lblTyLeDat = new System.Windows.Forms.Label();
            this.lblDiemTrungBinh = new System.Windows.Forms.Label();
            this.lblTongSoLuotThi = new System.Windows.Forms.Label();
            this.gbCheDoBaoCao = new System.Windows.Forms.GroupBox();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.cboMon = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblChedoXem = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.rdoTheoHocSinh = new System.Windows.Forms.RadioButton();
            this.txtMaHocSinh = new System.Windows.Forms.TextBox();
            this.rdoTheoLop = new System.Windows.Forms.RadioButton();
            this.lblChonTheoHocSinh = new System.Windows.Forms.Label();
            this.lblChonTheoLop = new System.Windows.Forms.Label();
            this.dgvKetQuaBaoCao = new System.Windows.Forms.DataGridView();
            this.gbTongQuan.SuspendLayout();
            this.gbCheDoBaoCao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // gbTongQuan
            // 
            this.gbTongQuan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbTongQuan.Controls.Add(this.lblTyLeDat);
            this.gbTongQuan.Controls.Add(this.lblDiemTrungBinh);
            this.gbTongQuan.Controls.Add(this.lblTongSoLuotThi);
            this.gbTongQuan.Location = new System.Drawing.Point(13, 134);
            this.gbTongQuan.Name = "gbTongQuan";
            this.gbTongQuan.Size = new System.Drawing.Size(1039, 63);
            this.gbTongQuan.TabIndex = 2;
            this.gbTongQuan.TabStop = false;
            this.gbTongQuan.Text = "Tổng quan thống kê";
            this.gbTongQuan.Enter += new System.EventHandler(this.gbTongQuan_Enter);
            // 
            // lblTyLeDat
            // 
            this.lblTyLeDat.AutoSize = true;
            this.lblTyLeDat.Location = new System.Drawing.Point(606, 33);
            this.lblTyLeDat.Name = "lblTyLeDat";
            this.lblTyLeDat.Size = new System.Drawing.Size(89, 13);
            this.lblTyLeDat.TabIndex = 9;
            this.lblTyLeDat.Text = "• Tỷ lệ Đạt (>=5):";
            // 
            // lblDiemTrungBinh
            // 
            this.lblDiemTrungBinh.AutoSize = true;
            this.lblDiemTrungBinh.Location = new System.Drawing.Point(322, 33);
            this.lblDiemTrungBinh.Name = "lblDiemTrungBinh";
            this.lblDiemTrungBinh.Size = new System.Drawing.Size(60, 13);
            this.lblDiemTrungBinh.TabIndex = 8;
            this.lblDiemTrungBinh.Text = "• Điểm TB:";
            // 
            // lblTongSoLuotThi
            // 
            this.lblTongSoLuotThi.AutoSize = true;
            this.lblTongSoLuotThi.Location = new System.Drawing.Point(12, 33);
            this.lblTongSoLuotThi.Name = "lblTongSoLuotThi";
            this.lblTongSoLuotThi.Size = new System.Drawing.Size(78, 13);
            this.lblTongSoLuotThi.TabIndex = 7;
            this.lblTongSoLuotThi.Text = "• Tổng lượt thi:";
            // 
            // gbCheDoBaoCao
            // 
            this.gbCheDoBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbCheDoBaoCao.Controls.Add(this.btnInBaoCao);
            this.gbCheDoBaoCao.Controls.Add(this.cboMon);
            this.gbCheDoBaoCao.Controls.Add(this.label3);
            this.gbCheDoBaoCao.Controls.Add(this.lblChedoXem);
            this.gbCheDoBaoCao.Controls.Add(this.cboLop);
            this.gbCheDoBaoCao.Controls.Add(this.rdoTheoHocSinh);
            this.gbCheDoBaoCao.Controls.Add(this.txtMaHocSinh);
            this.gbCheDoBaoCao.Controls.Add(this.rdoTheoLop);
            this.gbCheDoBaoCao.Controls.Add(this.lblChonTheoHocSinh);
            this.gbCheDoBaoCao.Controls.Add(this.lblChonTheoLop);
            this.gbCheDoBaoCao.Location = new System.Drawing.Point(13, 12);
            this.gbCheDoBaoCao.Name = "gbCheDoBaoCao";
            this.gbCheDoBaoCao.Size = new System.Drawing.Size(1039, 116);
            this.gbCheDoBaoCao.TabIndex = 3;
            this.gbCheDoBaoCao.TabStop = false;
            this.gbCheDoBaoCao.Text = "Chế độ & Bộ lọc báo cáo";
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.Location = new System.Drawing.Point(648, 40);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Size = new System.Drawing.Size(107, 23);
            this.btnInBaoCao.TabIndex = 9;
            this.btnInBaoCao.Text = "In báo cáo";
            this.btnInBaoCao.UseVisualStyleBackColor = true;
            this.btnInBaoCao.Click += new System.EventHandler(this.btnInReport_Click);
            // 
            // cboMon
            // 
            this.cboMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMon.FormattingEnabled = true;
            this.cboMon.Location = new System.Drawing.Point(85, 70);
            this.cboMon.Name = "cboMon";
            this.cboMon.Size = new System.Drawing.Size(121, 21);
            this.cboMon.TabIndex = 8;
            this.cboMon.SelectedIndexChanged += new System.EventHandler(this.cboMonHocBaoCao_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Môn học:";
            // 
            // lblChedoXem
            // 
            this.lblChedoXem.AutoSize = true;
            this.lblChedoXem.Location = new System.Drawing.Point(26, 19);
            this.lblChedoXem.Name = "lblChedoXem";
            this.lblChedoXem.Size = new System.Drawing.Size(67, 13);
            this.lblChedoXem.TabIndex = 6;
            this.lblChedoXem.Text = "Chế độ xem:";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            this.cboLop.Location = new System.Drawing.Point(85, 42);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(121, 21);
            this.cboLop.TabIndex = 5;
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.cboChonTheoLop_SelectedIndexChanged);
            // 
            // rdoTheoHocSinh
            // 
            this.rdoTheoHocSinh.AutoSize = true;
            this.rdoTheoHocSinh.Location = new System.Drawing.Point(265, 19);
            this.rdoTheoHocSinh.Name = "rdoTheoHocSinh";
            this.rdoTheoHocSinh.Size = new System.Drawing.Size(113, 17);
            this.rdoTheoHocSinh.TabIndex = 1;
            this.rdoTheoHocSinh.TabStop = true;
            this.rdoTheoHocSinh.Text = "Xem theo học sinh";
            this.rdoTheoHocSinh.UseVisualStyleBackColor = true;
            this.rdoTheoHocSinh.CheckedChanged += new System.EventHandler(this.rdoTheoHocSinh_CheckedChanged);
            // 
            // txtMaHocSinh
            // 
            this.txtMaHocSinh.Location = new System.Drawing.Point(309, 42);
            this.txtMaHocSinh.Name = "txtMaHocSinh";
            this.txtMaHocSinh.Size = new System.Drawing.Size(152, 20);
            this.txtMaHocSinh.TabIndex = 3;
            this.txtMaHocSinh.TextChanged += new System.EventHandler(this.txtMaHSBaoCao_TextChanged);
            // 
            // rdoTheoLop
            // 
            this.rdoTheoLop.AutoSize = true;
            this.rdoTheoLop.Checked = true;
            this.rdoTheoLop.Location = new System.Drawing.Point(147, 19);
            this.rdoTheoLop.Name = "rdoTheoLop";
            this.rdoTheoLop.Size = new System.Drawing.Size(87, 17);
            this.rdoTheoLop.TabIndex = 0;
            this.rdoTheoLop.TabStop = true;
            this.rdoTheoLop.Text = "Xem theo lớp";
            this.rdoTheoLop.UseVisualStyleBackColor = true;
            this.rdoTheoLop.CheckedChanged += new System.EventHandler(this.rdoTheoLop_CheckedChanged);
            // 
            // lblChonTheoHocSinh
            // 
            this.lblChonTheoHocSinh.AutoSize = true;
            this.lblChonTheoHocSinh.Location = new System.Drawing.Point(225, 45);
            this.lblChonTheoHocSinh.Name = "lblChonTheoHocSinh";
            this.lblChonTheoHocSinh.Size = new System.Drawing.Size(68, 13);
            this.lblChonTheoHocSinh.TabIndex = 2;
            this.lblChonTheoHocSinh.Text = "Mã học sinh:";
            // 
            // lblChonTheoLop
            // 
            this.lblChonTheoLop.AutoSize = true;
            this.lblChonTheoLop.Location = new System.Drawing.Point(23, 45);
            this.lblChonTheoLop.Name = "lblChonTheoLop";
            this.lblChonTheoLop.Size = new System.Drawing.Size(56, 13);
            this.lblChonTheoLop.TabIndex = 0;
            this.lblChonTheoLop.Text = "Chọn Lớp:";
            // 
            // dgvKetQuaBaoCao
            // 
            this.dgvKetQuaBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKetQuaBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQuaBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKetQuaBaoCao.Location = new System.Drawing.Point(13, 219);
            this.dgvKetQuaBaoCao.Name = "dgvKetQuaBaoCao";
            this.dgvKetQuaBaoCao.Size = new System.Drawing.Size(1054, 358);
            this.dgvKetQuaBaoCao.TabIndex = 4;
            // 
            // ucBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvKetQuaBaoCao);
            this.Controls.Add(this.gbCheDoBaoCao);
            this.Controls.Add(this.gbTongQuan);
            this.Name = "ucBaoCao";
            this.Size = new System.Drawing.Size(1070, 580);
            this.Load += new System.EventHandler(this.ucBaoCao_Load);
            this.gbTongQuan.ResumeLayout(false);
            this.gbTongQuan.PerformLayout();
            this.gbCheDoBaoCao.ResumeLayout(false);
            this.gbCheDoBaoCao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQuaBaoCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbTongQuan;
        private System.Windows.Forms.Label lblTyLeDat;
        private System.Windows.Forms.Label lblDiemTrungBinh;
        private System.Windows.Forms.Label lblTongSoLuotThi;
        private System.Windows.Forms.GroupBox gbCheDoBaoCao;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.ComboBox cboMon;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblChedoXem;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.RadioButton rdoTheoHocSinh;
        private System.Windows.Forms.TextBox txtMaHocSinh;
        private System.Windows.Forms.RadioButton rdoTheoLop;
        private System.Windows.Forms.Label lblChonTheoHocSinh;
        private System.Windows.Forms.Label lblChonTheoLop;
        private System.Windows.Forms.DataGridView dgvKetQuaBaoCao;
    }
}
