namespace QLThiTracNghiem.GUI
{
    partial class ucQuanLyMonHoc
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucQuanLyMonHoc));
            this.gbThongTinMonHoc = new System.Windows.Forms.GroupBox();
            this.btnSuaMon = new System.Windows.Forms.Button();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnLamMoiMon = new System.Windows.Forms.Button();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.nudThoiGian = new System.Windows.Forms.NumericUpDown();
            this.nudSoCauHoi = new System.Windows.Forms.NumericUpDown();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.lblThoiGianThi = new System.Windows.Forms.Label();
            this.lblSoCauHoi = new System.Windows.Forms.Label();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.lblMaMon = new System.Windows.Forms.Label();
            this.dgvMonHoc = new System.Windows.Forms.DataGridView();
            this.panelSearchMonHoc = new System.Windows.Forms.Panel();
            this.txtTimKiemMonHoc = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.gbThongTinMonHoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThoiGian)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoCauHoi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).BeginInit();
            this.panelSearchMonHoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // gbThongTinMonHoc
            // 
            this.gbThongTinMonHoc.Controls.Add(this.btnSuaMon);
            this.gbThongTinMonHoc.Controls.Add(this.btnXoaMon);
            this.gbThongTinMonHoc.Controls.Add(this.btnLamMoiMon);
            this.gbThongTinMonHoc.Controls.Add(this.btnThemMon);
            this.gbThongTinMonHoc.Controls.Add(this.nudThoiGian);
            this.gbThongTinMonHoc.Controls.Add(this.nudSoCauHoi);
            this.gbThongTinMonHoc.Controls.Add(this.txtTenMon);
            this.gbThongTinMonHoc.Controls.Add(this.txtMaMon);
            this.gbThongTinMonHoc.Controls.Add(this.lblThoiGianThi);
            this.gbThongTinMonHoc.Controls.Add(this.lblSoCauHoi);
            this.gbThongTinMonHoc.Controls.Add(this.lblTenMon);
            this.gbThongTinMonHoc.Controls.Add(this.lblMaMon);
            this.gbThongTinMonHoc.Location = new System.Drawing.Point(3, 13);
            this.gbThongTinMonHoc.Name = "gbThongTinMonHoc";
            this.gbThongTinMonHoc.Size = new System.Drawing.Size(475, 564);
            this.gbThongTinMonHoc.TabIndex = 1;
            this.gbThongTinMonHoc.TabStop = false;
            this.gbThongTinMonHoc.Text = "Thông tin & Cấu hình Môn thi";
            // 
            // btnSuaMon
            // 
            this.btnSuaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnSuaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaMon.FlatAppearance.BorderSize = 0;
            this.btnSuaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaMon.ForeColor = System.Drawing.Color.White;
            this.btnSuaMon.Location = new System.Drawing.Point(149, 232);
            this.btnSuaMon.Name = "btnSuaMon";
            this.btnSuaMon.Size = new System.Drawing.Size(80, 44);
            this.btnSuaMon.TabIndex = 11;
            this.btnSuaMon.Text = "Cập nhập";
            this.btnSuaMon.UseVisualStyleBackColor = false;
            this.btnSuaMon.Click += new System.EventHandler(this.btnSuaMon_Click);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnXoaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaMon.FlatAppearance.BorderSize = 0;
            this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaMon.ForeColor = System.Drawing.Color.White;
            this.btnXoaMon.Location = new System.Drawing.Point(264, 232);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(80, 44);
            this.btnXoaMon.TabIndex = 10;
            this.btnXoaMon.Text = "Xóa bỏ";
            this.btnXoaMon.UseVisualStyleBackColor = false;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // btnLamMoiMon
            // 
            this.btnLamMoiMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnLamMoiMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiMon.FlatAppearance.BorderSize = 0;
            this.btnLamMoiMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoiMon.ForeColor = System.Drawing.Color.White;
            this.btnLamMoiMon.Location = new System.Drawing.Point(379, 232);
            this.btnLamMoiMon.Name = "btnLamMoiMon";
            this.btnLamMoiMon.Size = new System.Drawing.Size(80, 44);
            this.btnLamMoiMon.TabIndex = 9;
            this.btnLamMoiMon.Text = "Làm mới";
            this.btnLamMoiMon.UseVisualStyleBackColor = false;
            this.btnLamMoiMon.Click += new System.EventHandler(this.btnLamMoiMon_Click);
            // 
            // btnThemMon
            // 
            this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnThemMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMon.FlatAppearance.BorderSize = 0;
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMon.ForeColor = System.Drawing.Color.White;
            this.btnThemMon.Location = new System.Drawing.Point(34, 232);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(80, 44);
            this.btnThemMon.TabIndex = 8;
            this.btnThemMon.Text = "Thêm mới";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // nudThoiGian
            // 
            this.nudThoiGian.Location = new System.Drawing.Point(141, 165);
            this.nudThoiGian.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudThoiGian.Name = "nudThoiGian";
            this.nudThoiGian.Size = new System.Drawing.Size(120, 20);
            this.nudThoiGian.TabIndex = 7;
            this.nudThoiGian.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // nudSoCauHoi
            // 
            this.nudSoCauHoi.CausesValidation = false;
            this.nudSoCauHoi.Location = new System.Drawing.Point(141, 123);
            this.nudSoCauHoi.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudSoCauHoi.Name = "nudSoCauHoi";
            this.nudSoCauHoi.Size = new System.Drawing.Size(120, 20);
            this.nudSoCauHoi.TabIndex = 6;
            this.nudSoCauHoi.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(141, 82);
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(100, 20);
            this.txtTenMon.TabIndex = 5;
            // 
            // txtMaMon
            // 
            this.txtMaMon.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaMon.Location = new System.Drawing.Point(141, 37);
            this.txtMaMon.Name = "txtMaMon";
            this.txtMaMon.Size = new System.Drawing.Size(100, 20);
            this.txtMaMon.TabIndex = 4;
            // 
            // lblThoiGianThi
            // 
            this.lblThoiGianThi.AutoSize = true;
            this.lblThoiGianThi.Location = new System.Drawing.Point(34, 165);
            this.lblThoiGianThi.Name = "lblThoiGianThi";
            this.lblThoiGianThi.Size = new System.Drawing.Size(73, 13);
            this.lblThoiGianThi.TabIndex = 3;
            this.lblThoiGianThi.Text = "Thòi giani thi :";
            // 
            // lblSoCauHoi
            // 
            this.lblSoCauHoi.AutoSize = true;
            this.lblSoCauHoi.Location = new System.Drawing.Point(31, 123);
            this.lblSoCauHoi.Name = "lblSoCauHoi";
            this.lblSoCauHoi.Size = new System.Drawing.Size(78, 13);
            this.lblSoCauHoi.TabIndex = 2;
            this.lblSoCauHoi.Text = "Số câu hỏi thi :";
            // 
            // lblTenMon
            // 
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Location = new System.Drawing.Point(31, 82);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Size = new System.Drawing.Size(76, 13);
            this.lblTenMon.TabIndex = 1;
            this.lblTenMon.Text = "Tên môn học :";
            // 
            // lblMaMon
            // 
            this.lblMaMon.AutoSize = true;
            this.lblMaMon.Location = new System.Drawing.Point(31, 40);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Size = new System.Drawing.Size(72, 13);
            this.lblMaMon.TabIndex = 0;
            this.lblMaMon.Text = "Mã môn học :";
            // 
            // dgvMonHoc
            // 
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvMonHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMonHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMonHoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvMonHoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMonHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvMonHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonHoc.EnableHeadersVisualStyles = false;
            this.dgvMonHoc.Location = new System.Drawing.Point(484, 53);
            this.dgvMonHoc.Name = "dgvMonHoc";
            this.dgvMonHoc.Size = new System.Drawing.Size(583, 524);
            this.dgvMonHoc.TabIndex = 2;
            this.dgvMonHoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMonHoc_CellClick);
            // 
            // panelSearchMonHoc
            // 
            this.panelSearchMonHoc.BackColor = System.Drawing.Color.White;
            this.panelSearchMonHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSearchMonHoc.Controls.Add(this.txtTimKiemMonHoc);
            this.panelSearchMonHoc.Controls.Add(this.pictureBox2);
            this.panelSearchMonHoc.Location = new System.Drawing.Point(493, 22);
            this.panelSearchMonHoc.Name = "panelSearchMonHoc";
            this.panelSearchMonHoc.Size = new System.Drawing.Size(250, 21);
            this.panelSearchMonHoc.TabIndex = 8;
            // 
            // txtTimKiemMonHoc
            // 
            this.txtTimKiemMonHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiemMonHoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiemMonHoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.txtTimKiemMonHoc.Location = new System.Drawing.Point(24, 0);
            this.txtTimKiemMonHoc.Margin = new System.Windows.Forms.Padding(0);
            this.txtTimKiemMonHoc.Multiline = true;
            this.txtTimKiemMonHoc.Name = "txtTimKiemMonHoc";
            this.txtTimKiemMonHoc.Size = new System.Drawing.Size(224, 19);
            this.txtTimKiemMonHoc.TabIndex = 1;
            this.txtTimKiemMonHoc.TextChanged += new System.EventHandler(this.txtTimKiemMonHoc_TextChanged);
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
            // ucQuanLyMonHoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelSearchMonHoc);
            this.Controls.Add(this.dgvMonHoc);
            this.Controls.Add(this.gbThongTinMonHoc);
            this.Name = "ucQuanLyMonHoc";
            this.Size = new System.Drawing.Size(1070, 580);
            this.Load += new System.EventHandler(this.ucQuanLyMonHoc_Load);
            this.gbThongTinMonHoc.ResumeLayout(false);
            this.gbThongTinMonHoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThoiGian)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoCauHoi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).EndInit();
            this.panelSearchMonHoc.ResumeLayout(false);
            this.panelSearchMonHoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbThongTinMonHoc;
        private System.Windows.Forms.Button btnSuaMon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnLamMoiMon;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.NumericUpDown nudThoiGian;
        private System.Windows.Forms.NumericUpDown nudSoCauHoi;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.Label lblThoiGianThi;
        private System.Windows.Forms.Label lblSoCauHoi;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.DataGridView dgvMonHoc;
        private System.Windows.Forms.Panel panelSearchMonHoc;
        private System.Windows.Forms.TextBox txtTimKiemMonHoc;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
