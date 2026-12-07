namespace QLThiTracNghiem.GUI
{
    partial class ucQuanLyCauHoi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucQuanLyCauHoi));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.gbThongTinCauHoi = new System.Windows.Forms.GroupBox();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.btnLamMoiCH = new System.Windows.Forms.Button();
            this.btnXoaCH = new System.Windows.Forms.Button();
            this.btnSuaCH = new System.Windows.Forms.Button();
            this.btnThemCH = new System.Windows.Forms.Button();
            this.gbDapAn = new System.Windows.Forms.GroupBox();
            this.chkDungC = new System.Windows.Forms.CheckBox();
            this.txtDapAnD = new System.Windows.Forms.TextBox();
            this.txtDapAnC = new System.Windows.Forms.TextBox();
            this.chkDungD = new System.Windows.Forms.CheckBox();
            this.txtDapAnB = new System.Windows.Forms.TextBox();
            this.txtDapAnA = new System.Windows.Forms.TextBox();
            this.chkDungB = new System.Windows.Forms.CheckBox();
            this.chkDungA = new System.Windows.Forms.CheckBox();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.cboLocMonHoc = new System.Windows.Forms.ComboBox();
            this.pnlSearchBox = new System.Windows.Forms.Panel();
            this.txtTimKiemCauHoi = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblLocMonHoc = new System.Windows.Forms.Label();
            this.dgvCauHoi = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.gbThongTinCauHoi.SuspendLayout();
            this.gbDapAn.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            this.pnlSearchBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCauHoi)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.gbThongTinCauHoi);
            this.splitContainer.Panel1MinSize = 520;
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.AutoScroll = true;
            this.splitContainer.Panel2.Controls.Add(this.pnlFilterBar);
            this.splitContainer.Panel2.Controls.Add(this.dgvCauHoi);
            this.splitContainer.Size = new System.Drawing.Size(1070, 580);
            this.splitContainer.SplitterDistance = 520;
            this.splitContainer.TabIndex = 5;
            // 
            // gbThongTinCauHoi
            // 
            this.gbThongTinCauHoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gbThongTinCauHoi.Controls.Add(this.cboMonHoc);
            this.gbThongTinCauHoi.Controls.Add(this.lblMonHoc);
            this.gbThongTinCauHoi.Controls.Add(this.btnLamMoiCH);
            this.gbThongTinCauHoi.Controls.Add(this.btnXoaCH);
            this.gbThongTinCauHoi.Controls.Add(this.btnSuaCH);
            this.gbThongTinCauHoi.Controls.Add(this.btnThemCH);
            this.gbThongTinCauHoi.Controls.Add(this.gbDapAn);
            this.gbThongTinCauHoi.Controls.Add(this.txtNoiDung);
            this.gbThongTinCauHoi.Controls.Add(this.lblNoiDung);
            this.gbThongTinCauHoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbThongTinCauHoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbThongTinCauHoi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbThongTinCauHoi.Location = new System.Drawing.Point(3, 3);
            this.gbThongTinCauHoi.Name = "gbThongTinCauHoi";
            this.gbThongTinCauHoi.Size = new System.Drawing.Size(480, 572);
            this.gbThongTinCauHoi.TabIndex = 0;
            this.gbThongTinCauHoi.TabStop = false;
            this.gbThongTinCauHoi.Text = "Thông tin câu hỏi";
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(100, 25);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(326, 21);
            this.cboMonHoc.TabIndex = 10;
            // 
            // lblMonHoc
            // 
            this.lblMonHoc.AutoSize = true;
            this.lblMonHoc.Location = new System.Drawing.Point(11, 25);
            this.lblMonHoc.Name = "lblMonHoc";
            this.lblMonHoc.Size = new System.Drawing.Size(57, 13);
            this.lblMonHoc.TabIndex = 9;
            this.lblMonHoc.Text = "Môn học:";
            // 
            // btnLamMoiCH
            // 
            this.btnLamMoiCH.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLamMoiCH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiCH.FlatAppearance.BorderSize = 0;
            this.btnLamMoiCH.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoiCH.Location = new System.Drawing.Point(371, 475);
            this.btnLamMoiCH.Name = "btnLamMoiCH";
            this.btnLamMoiCH.Size = new System.Drawing.Size(80, 44);
            this.btnLamMoiCH.TabIndex = 8;
            this.btnLamMoiCH.Text = "Làm mới";
            this.btnLamMoiCH.UseVisualStyleBackColor = true;
            this.btnLamMoiCH.Click += new System.EventHandler(this.btnLamMoiCH_Click);
            // 
            // btnXoaCH
            // 
            this.btnXoaCH.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoaCH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaCH.FlatAppearance.BorderSize = 0;
            this.btnXoaCH.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaCH.Location = new System.Drawing.Point(257, 475);
            this.btnXoaCH.Name = "btnXoaCH";
            this.btnXoaCH.Size = new System.Drawing.Size(80, 44);
            this.btnXoaCH.TabIndex = 7;
            this.btnXoaCH.Text = "Xóa câu hỏi";
            this.btnXoaCH.UseVisualStyleBackColor = true;
            this.btnXoaCH.Click += new System.EventHandler(this.btnXoaCH_Click);
            // 
            // btnSuaCH
            // 
            this.btnSuaCH.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSuaCH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaCH.FlatAppearance.BorderSize = 0;
            this.btnSuaCH.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaCH.Location = new System.Drawing.Point(143, 475);
            this.btnSuaCH.Name = "btnSuaCH";
            this.btnSuaCH.Size = new System.Drawing.Size(80, 44);
            this.btnSuaCH.TabIndex = 6;
            this.btnSuaCH.Text = "Sửa câu hỏi";
            this.btnSuaCH.UseVisualStyleBackColor = true;
            this.btnSuaCH.Click += new System.EventHandler(this.btnSuaCH_Click);
            // 
            // btnThemCH
            // 
            this.btnThemCH.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemCH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemCH.FlatAppearance.BorderSize = 0;
            this.btnThemCH.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemCH.Location = new System.Drawing.Point(29, 475);
            this.btnThemCH.Name = "btnThemCH";
            this.btnThemCH.Size = new System.Drawing.Size(80, 44);
            this.btnThemCH.TabIndex = 5;
            this.btnThemCH.Text = "Thêm câu hỏi";
            this.btnThemCH.UseVisualStyleBackColor = true;
            this.btnThemCH.Click += new System.EventHandler(this.btnThemCH_Click);
            // 
            // gbDapAn
            // 
            this.gbDapAn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbDapAn.Controls.Add(this.chkDungC);
            this.gbDapAn.Controls.Add(this.txtDapAnD);
            this.gbDapAn.Controls.Add(this.txtDapAnC);
            this.gbDapAn.Controls.Add(this.chkDungD);
            this.gbDapAn.Controls.Add(this.txtDapAnB);
            this.gbDapAn.Controls.Add(this.txtDapAnA);
            this.gbDapAn.Controls.Add(this.chkDungB);
            this.gbDapAn.Controls.Add(this.chkDungA);
            this.gbDapAn.Location = new System.Drawing.Point(9, 148);
            this.gbDapAn.Name = "gbDapAn";
            this.gbDapAn.Size = new System.Drawing.Size(447, 277);
            this.gbDapAn.TabIndex = 4;
            this.gbDapAn.TabStop = false;
            this.gbDapAn.Text = "Danh sách đáp án";
            // 
            // chkDungC
            // 
            this.chkDungC.AutoSize = true;
            this.chkDungC.Location = new System.Drawing.Point(6, 148);
            this.chkDungC.Name = "chkDungC";
            this.chkDungC.Size = new System.Drawing.Size(33, 17);
            this.chkDungC.TabIndex = 12;
            this.chkDungC.Text = "C";
            this.chkDungC.UseVisualStyleBackColor = true;
            // 
            // txtDapAnD
            // 
            this.txtDapAnD.Location = new System.Drawing.Point(47, 217);
            this.txtDapAnD.Multiline = true;
            this.txtDapAnD.Name = "txtDapAnD";
            this.txtDapAnD.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDapAnD.Size = new System.Drawing.Size(368, 35);
            this.txtDapAnD.TabIndex = 5;
            // 
            // txtDapAnC
            // 
            this.txtDapAnC.Location = new System.Drawing.Point(46, 148);
            this.txtDapAnC.Multiline = true;
            this.txtDapAnC.Name = "txtDapAnC";
            this.txtDapAnC.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDapAnC.Size = new System.Drawing.Size(368, 35);
            this.txtDapAnC.TabIndex = 6;
            // 
            // chkDungD
            // 
            this.chkDungD.AutoSize = true;
            this.chkDungD.Location = new System.Drawing.Point(7, 219);
            this.chkDungD.Name = "chkDungD";
            this.chkDungD.Size = new System.Drawing.Size(34, 17);
            this.chkDungD.TabIndex = 11;
            this.chkDungD.Text = "D";
            this.chkDungD.UseVisualStyleBackColor = true;
            // 
            // txtDapAnB
            // 
            this.txtDapAnB.Location = new System.Drawing.Point(46, 83);
            this.txtDapAnB.Multiline = true;
            this.txtDapAnB.Name = "txtDapAnB";
            this.txtDapAnB.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDapAnB.Size = new System.Drawing.Size(368, 35);
            this.txtDapAnB.TabIndex = 7;
            // 
            // txtDapAnA
            // 
            this.txtDapAnA.Location = new System.Drawing.Point(46, 19);
            this.txtDapAnA.Multiline = true;
            this.txtDapAnA.Name = "txtDapAnA";
            this.txtDapAnA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDapAnA.Size = new System.Drawing.Size(368, 35);
            this.txtDapAnA.TabIndex = 8;
            // 
            // chkDungB
            // 
            this.chkDungB.AutoSize = true;
            this.chkDungB.Location = new System.Drawing.Point(6, 83);
            this.chkDungB.Name = "chkDungB";
            this.chkDungB.Size = new System.Drawing.Size(33, 17);
            this.chkDungB.TabIndex = 10;
            this.chkDungB.Text = "B";
            this.chkDungB.UseVisualStyleBackColor = true;
            // 
            // chkDungA
            // 
            this.chkDungA.AutoSize = true;
            this.chkDungA.Location = new System.Drawing.Point(7, 19);
            this.chkDungA.Name = "chkDungA";
            this.chkDungA.Size = new System.Drawing.Size(34, 17);
            this.chkDungA.TabIndex = 9;
            this.chkDungA.Text = "A";
            this.chkDungA.UseVisualStyleBackColor = true;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNoiDung.Location = new System.Drawing.Point(115, 62);
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNoiDung.Size = new System.Drawing.Size(339, 71);
            this.txtNoiDung.TabIndex = 3;
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Location = new System.Drawing.Point(11, 62);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(98, 13);
            this.lblNoiDung.TabIndex = 1;
            this.lblNoiDung.Text = "Nội dung câu hỏi";
            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFilterBar.Controls.Add(this.cboLocMonHoc);
            this.pnlFilterBar.Controls.Add(this.pnlSearchBox);
            this.pnlFilterBar.Controls.Add(this.lblLocMonHoc);
            this.pnlFilterBar.Location = new System.Drawing.Point(19, 3);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Size = new System.Drawing.Size(522, 61);
            this.pnlFilterBar.TabIndex = 5;
            // 
            // cboLocMonHoc
            // 
            this.cboLocMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocMonHoc.FormattingEnabled = true;
            this.cboLocMonHoc.Location = new System.Drawing.Point(106, 21);
            this.cboLocMonHoc.Name = "cboLocMonHoc";
            this.cboLocMonHoc.Size = new System.Drawing.Size(121, 21);
            this.cboLocMonHoc.TabIndex = 2;
            // 
            // pnlSearchBox
            // 
            this.pnlSearchBox.BackColor = System.Drawing.Color.White;
            this.pnlSearchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchBox.Controls.Add(this.txtTimKiemCauHoi);
            this.pnlSearchBox.Controls.Add(this.pictureBox1);
            this.pnlSearchBox.Location = new System.Drawing.Point(253, 21);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.Size = new System.Drawing.Size(250, 22);
            this.pnlSearchBox.TabIndex = 4;
            // 
            // txtTimKiemCauHoi
            // 
            this.txtTimKiemCauHoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiemCauHoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiemCauHoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiemCauHoi.Location = new System.Drawing.Point(24, 0);
            this.txtTimKiemCauHoi.Margin = new System.Windows.Forms.Padding(0);
            this.txtTimKiemCauHoi.Multiline = true;
            this.txtTimKiemCauHoi.Name = "txtTimKiemCauHoi";
            this.txtTimKiemCauHoi.Size = new System.Drawing.Size(224, 20);
            this.txtTimKiemCauHoi.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 20);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblLocMonHoc
            // 
            this.lblLocMonHoc.AutoSize = true;
            this.lblLocMonHoc.Location = new System.Drawing.Point(9, 24);
            this.lblLocMonHoc.Name = "lblLocMonHoc";
            this.lblLocMonHoc.Size = new System.Drawing.Size(75, 13);
            this.lblLocMonHoc.TabIndex = 1;
            this.lblLocMonHoc.Text = "Lọc theo môn:";
            // 
            // dgvCauHoi
            // 
            this.dgvCauHoi.AllowUserToAddRows = false;
            this.dgvCauHoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCauHoi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCauHoi.BackgroundColor = System.Drawing.Color.White;
            this.dgvCauHoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCauHoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCauHoi.EnableHeadersVisualStyles = false;
            this.dgvCauHoi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCauHoi.Location = new System.Drawing.Point(19, 62);
            this.dgvCauHoi.Name = "dgvCauHoi";
            this.dgvCauHoi.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCauHoi.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCauHoi.RowHeadersWidth = 32;
            this.dgvCauHoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCauHoi.Size = new System.Drawing.Size(522, 513);
            this.dgvCauHoi.TabIndex = 3;
            this.dgvCauHoi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCauHoi_CellClick);
            // 
            // ucQuanLyCauHoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer);
            this.Name = "ucQuanLyCauHoi";
            this.Size = new System.Drawing.Size(1070, 580);
            this.Load += new System.EventHandler(this.ucQuanLyCauHoi_Load);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.gbThongTinCauHoi.ResumeLayout(false);
            this.gbThongTinCauHoi.PerformLayout();
            this.gbDapAn.ResumeLayout(false);
            this.gbDapAn.PerformLayout();
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            this.pnlSearchBox.ResumeLayout(false);
            this.pnlSearchBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCauHoi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.GroupBox gbThongTinCauHoi;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblMonHoc;
        private System.Windows.Forms.Button btnLamMoiCH;
        private System.Windows.Forms.Button btnXoaCH;
        private System.Windows.Forms.Button btnSuaCH;
        private System.Windows.Forms.Button btnThemCH;
        private System.Windows.Forms.GroupBox gbDapAn;
        private System.Windows.Forms.CheckBox chkDungC;
        private System.Windows.Forms.TextBox txtDapAnD;
        private System.Windows.Forms.TextBox txtDapAnC;
        private System.Windows.Forms.CheckBox chkDungD;
        private System.Windows.Forms.TextBox txtDapAnB;
        private System.Windows.Forms.TextBox txtDapAnA;
        private System.Windows.Forms.CheckBox chkDungB;
        private System.Windows.Forms.CheckBox chkDungA;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.ComboBox cboLocMonHoc;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.TextBox txtTimKiemCauHoi;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblLocMonHoc;
        private System.Windows.Forms.DataGridView dgvCauHoi;
    }
}
