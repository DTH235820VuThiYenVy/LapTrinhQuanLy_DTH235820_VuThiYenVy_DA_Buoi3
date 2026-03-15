using QuanLyCuaHangMyPham.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangMyPham.Forms
{
    public partial class frmXacThuc : Form
    {
        QLCHMPDbContext _context = new QLCHMPDbContext();
        public frmXacThuc()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Tìm tài khoản trong CSDL
            // 1. Tìm trong bảng TAIKHOAN thay vì NHANVIEN
            var taiKhoan = _context.TaiKhoan.SingleOrDefault(tk => tk.TenDangNhap == txtTenDangNhap.Text);

            // 2. Các bước sau giữ nguyên y chang
            if (taiKhoan != null && BC.Verify(txtMatKhau.Text, taiKhoan.MatKhau))
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                // Truyền quyền hạn (0, 1, 2, 3) sang Form Main
                frmKhoiDong fMain = new frmKhoiDong(taiKhoan.QuyenHan);
                this.Hide();
                fMain.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu. Vui lòng thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();

            txtTenDangNhap.Focus();
        }
    }
}

