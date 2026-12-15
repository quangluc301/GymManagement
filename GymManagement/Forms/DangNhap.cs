using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Utils;

namespace GymManagement.Forms
{
    public partial class DangNhap : Form
    {
        public static TaiKhoan? TaiKhoanHienTai { get; private set; }

        public DangNhap()
        {
            InitializeComponent();
        }

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show(ValidationHelper.nhapTaiKhoanMatKhau, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            try
            {
                using var db = new GymDbContext();

                // Lấy bản ghi đầu tiên thỏa mã điều kiện
                var tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == user);

                if (tk == null || !PasswordHelper.Verify(pass, tk.MatKhau))
                {
                    MessageBox.Show(ValidationHelper.nhapSaiMatKhau, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                if (!tk.TrangThai)
                {
                    MessageBox.Show(ValidationHelper.taiKhoanBiKhoa, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiKhoanHienTai = tk;

                MessageBox.Show(ValidationHelper.dangNhapThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                using (var frmTrangChu = new TrangChu())
                {
                    frmTrangChu.ShowDialog();
                }

                if (TaiKhoanHienTai != null)
                {
                    this.Close();
                }
                else
                {
                    txtMatKhau.Clear();
                    this.Show();
                    txtTenDangNhap.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiKetNoiCSDL +ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        public static void DangXuat()
        {
            TaiKhoanHienTai = null;
        }
    }
}