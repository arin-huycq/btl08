using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Windows.Forms;

namespace QLThiTracNghiem.GUI
{
    public partial class frmBaoCaoViewer : Form
    {
        public frmBaoCaoViewer() {
            InitializeComponent();
        }

        // Constructor nạp báo cáo đã truyền dữ liệu
        public frmBaoCaoViewer(ReportDocument rpt) : this() {
            crvViewer.ReportSource = rpt;
        }

        private void crvViewer_Load(object sender, EventArgs e) {

        }
    }
}

