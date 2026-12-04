using System;
using System.Configuration;
using System.Data.SqlClient;

using System.Threading.Tasks;
using System.Windows.Forms;
using QLThiTracNghiem.BLL;

namespace QLThiTracNghiem.GUI
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            AcceptButton = btnDangNhap;
            txtTaiKhoan.MaxLength = 20;
        }

        private void BaoLoi(string message)
        {
            MessageBox.Show(this, message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtMatKhau.Clear();
            txtMatKhau.Focus();
        }

        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            string ma = txtTaiKhoan.Text.Trim();
            string password = txtMatKhau.Text;
            if (ma.Length == 0 || password.Length == 0)
            {
                BaoLoi("Vui lòng nhập tài khoản và mật khẩu.");
                return;
            }

            btnDangNhap.Enabled = false;

            try
            {
                var user = await Task.Run(() => NguoiDungBLL.DangNhap(ma, password));
                if (IsDisposed) return;
                txtMatKhau.Clear();
                if (user == null)
                {
                    BaoLoi("Sai tài khoản hoặc mật khẩu.");
                    txtMatKhau.Focus();
                    return;
                }

                Form destination;
                switch (user.VaiTro)
                {
                    case "GiaoVien": destination = new frmMainGiaoVien(user); break;
                    case "HocSinh": destination = new frmChonMonThi(user); break;
                    default: BaoLoi("Vai trò tài khoản không hợp lệ."); return;
                }

                using (destination)
                {
                    Hide();
                    destination.ShowDialog();
                    if (IsDisposed) return;
                    Show();
                    txtTaiKhoan.SelectAll();
                    txtTaiKhoan.Focus();
                }
            }
            catch (SqlException)
            {
                BaoLoi("Không thể truy cập dữ liệu đăng nhập. Kiểm tra SQL Server và bộ SQL chung.");
            }
            catch (ConfigurationErrorsException)
            {
                BaoLoi("Kiểm tra cấu hình kết nối trong App.config.");
            }
            finally
            {
                if (!IsDisposed) btnDangNhap.Enabled = true;
            }
        }
    }
}

