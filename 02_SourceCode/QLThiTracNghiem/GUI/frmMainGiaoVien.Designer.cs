using System.Drawing;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    partial class frmMainGiaoVien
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpQuanLyMonHoc = new System.Windows.Forms.TabPage();
            this.tpQuanLyHocSinh = new System.Windows.Forms.TabPage();
            this.tpQuanLyCauHoi = new System.Windows.Forms.TabPage();
            this.tpBaoCao = new System.Windows.Forms.TabPage();
            this.mnsMain = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmQuanLyMonHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmQuanLyHS = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmQuanLyCauHoi = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.tabMain.SuspendLayout();
            this.tpQuanLyMonHoc.SuspendLayout();
            this.tpQuanLyHocSinh.SuspendLayout();
            this.tpQuanLyCauHoi.SuspendLayout();
            this.tpBaoCao.SuspendLayout();
            this.mnsMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tpQuanLyMonHoc);
            this.tabMain.Controls.Add(this.tpQuanLyHocSinh);
            this.tabMain.Controls.Add(this.tpQuanLyCauHoi);
            this.tabMain.Controls.Add(this.tpBaoCao);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 24);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1084, 617);
            this.tabMain.TabIndex = 1;
            // 
            // tpQuanLyMonHoc
            // 
            this.tpQuanLyMonHoc.Location = new System.Drawing.Point(4, 22);
            this.tpQuanLyMonHoc.Name = "tpQuanLyMonHoc";
            this.tpQuanLyMonHoc.Padding = new System.Windows.Forms.Padding(3);
            this.tpQuanLyMonHoc.Size = new System.Drawing.Size(1076, 591);
            this.tpQuanLyMonHoc.TabIndex = 3;
            this.tpQuanLyMonHoc.Text = "Quản lý môn học";
            this.tpQuanLyMonHoc.UseVisualStyleBackColor = true;
            // 
            // 
            // 
            // tpQuanLyHocSinh
            // 
            this.tpQuanLyHocSinh.Location = new System.Drawing.Point(4, 22);
            this.tpQuanLyHocSinh.Name = "tpQuanLyHocSinh";
            this.tpQuanLyHocSinh.Padding = new System.Windows.Forms.Padding(3);
            this.tpQuanLyHocSinh.Size = new System.Drawing.Size(1076, 591);
            this.tpQuanLyHocSinh.TabIndex = 0;
            this.tpQuanLyHocSinh.Text = "Quản lý Lớp & Học sinh";
            this.tpQuanLyHocSinh.UseVisualStyleBackColor = true;
            // 
            // 
            // 
            // tpQuanLyCauHoi
            // 
            this.tpQuanLyCauHoi.Location = new System.Drawing.Point(4, 22);
            this.tpQuanLyCauHoi.Name = "tpQuanLyCauHoi";
            this.tpQuanLyCauHoi.Padding = new System.Windows.Forms.Padding(3);
            this.tpQuanLyCauHoi.Size = new System.Drawing.Size(1076, 591);
            this.tpQuanLyCauHoi.TabIndex = 1;
            this.tpQuanLyCauHoi.Text = "Quản lý câu hỏi";
            this.tpQuanLyCauHoi.UseVisualStyleBackColor = true;
            // 
            // 
            // 
            // tpBaoCao
            // 
            this.tpBaoCao.Location = new System.Drawing.Point(4, 22);
            this.tpBaoCao.Name = "tpBaoCao";
            this.tpBaoCao.Padding = new System.Windows.Forms.Padding(3);
            this.tpBaoCao.Size = new System.Drawing.Size(1076, 591);
            this.tpBaoCao.TabIndex = 2;
            this.tpBaoCao.Text = "Báo cáo";
            this.tpBaoCao.UseVisualStyleBackColor = true;
            // 
            // 
            // 
            // mnsMain
            // 
            this.mnsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem});
            this.mnsMain.Location = new System.Drawing.Point(0, 0);
            this.mnsMain.Name = "mnsMain";
            this.mnsMain.Size = new System.Drawing.Size(1084, 24);
            this.mnsMain.TabIndex = 2;
            this.mnsMain.Text = "Menu";
            // 
            // toolStripMenuItem
            // 
            this.toolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmHeThong,
            this.tsmChucNang});
            this.toolStripMenuItem.Name = "toolStripMenuItem";
            this.toolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.toolStripMenuItem.Text = "Menu";
            // 
            // tsmHeThong
            // 
            this.tsmHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmDangXuat,
            this.tsmThoat});
            this.tsmHeThong.Name = "tsmHeThong";
            this.tsmHeThong.Size = new System.Drawing.Size(132, 22);
            this.tsmHeThong.Text = "Hệ thống";
            // 
            // tsmDangXuat
            // 
            this.tsmDangXuat.Name = "tsmDangXuat";
            this.tsmDangXuat.Size = new System.Drawing.Size(128, 22);
            this.tsmDangXuat.Text = "Đăng xuất";
            this.tsmDangXuat.Click += new System.EventHandler(this.tsmDangXuat_Click);
            // 
            // tsmThoat
            // 
            this.tsmThoat.Name = "tsmThoat";
            this.tsmThoat.Size = new System.Drawing.Size(128, 22);
            this.tsmThoat.Text = "Thoát";
            this.tsmThoat.Click += new System.EventHandler(this.tsmThoat_Click);
            // 
            // tsmChucNang
            // 
            this.tsmChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmQuanLyMonHoc,
            this.tsmQuanLyHS,
            this.tsmQuanLyCauHoi,
            this.tsmBaoCao});
            this.tsmChucNang.Name = "tsmChucNang";
            this.tsmChucNang.Size = new System.Drawing.Size(132, 22);
            this.tsmChucNang.Text = "Chức năng";
            // 
            // tsmQuanLyMonHoc
            // 
            this.tsmQuanLyMonHoc.Name = "tsmQuanLyMonHoc";
            this.tsmQuanLyMonHoc.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.tsmQuanLyMonHoc.Size = new System.Drawing.Size(206, 22);
            this.tsmQuanLyMonHoc.Text = "Quản lý môn học";
            this.tsmQuanLyMonHoc.Click += new System.EventHandler(this.tsmQuanLyMonHoc_Click);
            // 
            // tsmQuanLyHS
            // 
            this.tsmQuanLyHS.Name = "tsmQuanLyHS";
            this.tsmQuanLyHS.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.tsmQuanLyHS.Size = new System.Drawing.Size(206, 22);
            this.tsmQuanLyHS.Text = "Quản lý học sinh";
            this.tsmQuanLyHS.Click += new System.EventHandler(this.tsmQuanLyHS_Click);
            // 
            // tsmQuanLyCauHoi
            // 
            this.tsmQuanLyCauHoi.Name = "tsmQuanLyCauHoi";
            this.tsmQuanLyCauHoi.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D3)));
            this.tsmQuanLyCauHoi.Size = new System.Drawing.Size(206, 22);
            this.tsmQuanLyCauHoi.Text = "Quản lý câu hỏi";
            this.tsmQuanLyCauHoi.Click += new System.EventHandler(this.tsmQuanLyCauHoi_Click);
            // 
            // tsmBaoCao
            // 
            this.tsmBaoCao.Name = "tsmBaoCao";
            this.tsmBaoCao.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D4)));
            this.tsmBaoCao.Size = new System.Drawing.Size(206, 22);
            this.tsmBaoCao.Text = "Báo cáo";
            this.tsmBaoCao.Click += new System.EventHandler(this.tsmBaoCao_Click);
            // 
            // 
            // 
            // 
            // 
            // frmMainGiaoVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1084, 641);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.mnsMain);
            this.KeyPreview = true;
            this.MainMenuStrip = this.mnsMain;
            this.Name = "frmMainGiaoVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giáo viên ";
            this.tabMain.ResumeLayout(false);
            this.tpQuanLyMonHoc.ResumeLayout(false);
            this.tpQuanLyHocSinh.ResumeLayout(false);
            this.tpQuanLyCauHoi.ResumeLayout(false);
            this.tpBaoCao.ResumeLayout(false);
            this.mnsMain.ResumeLayout(false);
            this.mnsMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpQuanLyHocSinh;
        private System.Windows.Forms.TabPage tpQuanLyCauHoi;
        private System.Windows.Forms.TabPage tpBaoCao;
        private System.Windows.Forms.MenuStrip mnsMain;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmHeThong;
        private System.Windows.Forms.ToolStripMenuItem tsmDangXuat;
        private System.Windows.Forms.ToolStripMenuItem tsmThoat;
        private System.Windows.Forms.ToolStripMenuItem tsmChucNang;
        private System.Windows.Forms.ToolStripMenuItem tsmQuanLyHS;
        private System.Windows.Forms.ToolStripMenuItem tsmQuanLyCauHoi;
        private System.Windows.Forms.ToolStripMenuItem tsmBaoCao;
        private System.Windows.Forms.TabPage tpQuanLyMonHoc;
        private ToolStripMenuItem tsmQuanLyMonHoc;
    }
}
