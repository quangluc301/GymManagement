using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Utils;

namespace GymManagement.Forms
{
    public partial class FrmTaiKhoan : Form
    {
        public FrmTaiKhoan()
        {
            InitializeComponent();
            TrangTriBang();
        }

        private void TrangTriBang()
        {
            dgvTaiKhoan.EnableHeadersVisualStyles = false;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvTaiKhoan.ColumnHeadersHeight = 40;
            dgvTaiKhoan.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvTaiKhoan.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvTaiKhoan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvTaiKhoan.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvTaiKhoan.RowTemplate.Height = 35;
            dgvTaiKhoan.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void FrmTaiKhoan_Resize(object? sender, EventArgs e)
        {
            pnlGrid.Left = pnlForm.Right + 18;
            pnlGrid.Width = this.ClientSize.Width - pnlForm.Width - 18;
            dgvTaiKhoan.Location = new Point(18, 58);
            dgvTaiKhoan.Size = new Size(pnlGrid.ClientSize.Width - 36, pnlGrid.ClientSize.Height - 76);
        }

        private void FrmTaiKhoan_Load(object? sender, EventArgs e)
        {
            FrmTaiKhoan_Resize(sender, e);
            LamMoiNhapLieu();
            TaiDanhSachTaiKhoan();
        }

        private void LamMoiNhapLieu()
        {
            txtTenDangNhap.ReadOnly = false;
            txtTenDangNhap.BackColor = Color.White;
            txtTenDangNhap.Clear();

            txtMatKhau.Clear();
            txtMatKhau.PlaceholderText = "Nhập mật khẩu...";
            lblMatKhau.Text = "Mật khẩu *";

            txtHoTen.Clear();
            cboVaiTro.SelectedIndex = 0;
            chkTrangThai.Checked = true;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtTenDangNhap.Focus();
        }

        private void TaiDanhSachTaiKhoan(string tuKhoa = "")
        {
            try
            {
                using var db = new GymDbContext();
                var query = db.TaiKhoans.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.Trim().ToLower();
                    query = query.Where(x =>
                        x.TenDangNhap.ToLower().Contains(tuKhoa) ||
                        x.HoTenNV.ToLower().Contains(tuKhoa));
                }

                var danhSach = query
                    .OrderBy(x => x.VaiTro)
                    .ThenBy(x => x.TenDangNhap)
                    .Select(x => new
                    {
                        x.TenDangNhap,
                        x.HoTenNV,
                        x.VaiTro,
                        TrangThaiHienThi = x.TrangThai ? "Đang hoạt động" : "Đã khóa"
                    })
                    .ToList();

                dgvTaiKhoan.DataSource = danhSach;

                if (dgvTaiKhoan.Columns.Count >= 4)
                {
                    dgvTaiKhoan.Columns[0].HeaderText = "Tên đăng nhập";
                    dgvTaiKhoan.Columns[1].HeaderText = "Họ và tên";
                    dgvTaiKhoan.Columns[2].HeaderText = "Vai trò";
                    dgvTaiKhoan.Columns[3].HeaderText = "Trạng thái";

                    dgvTaiKhoan.Columns[0].FillWeight = 24;
                    dgvTaiKhoan.Columns[1].FillWeight = 34;
                    dgvTaiKhoan.Columns[2].FillWeight = 18;
                    dgvTaiKhoan.Columns[3].FillWeight = 24;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách tài khoản:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                if (db.TaiKhoans.Any(x => x.TenDangNhap.ToLower() == tenDN.ToLower()))
                {
                    MessageBox.Show("Tên đăng nhập này đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }

                var tk = new TaiKhoan
                {
                    TenDangNhap = tenDN,
                    MatKhau = PasswordHelper.Hash(matKhau),
                    HoTenNV = hoTen,
                    VaiTro = cboVaiTro.Text,
                    TrangThai = chkTrangThai.Checked
                };

                db.TaiKhoans.Add(tk);
                db.SaveChanges();

                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachTaiKhoan(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo tài khoản:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Không cho tự khóa tài khoản đang đăng nhập
            if (DangNhap.TaiKhoanHienTai?.TenDangNhap.Equals(tenDN, StringComparison.OrdinalIgnoreCase) == true && !chkTrangThai.Checked)
            {
                MessageBox.Show("Không thể khóa tài khoản bạn đang sử dụng để đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkTrangThai.Checked = true;
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDN);
                if (tk == null) return;

                tk.HoTenNV = hoTen;
                tk.VaiTro = cboVaiTro.Text;
                tk.TrangThai = chkTrangThai.Checked;

                // Nếu có nhập mật khẩu mới thì băm lại, để trống thì giữ nguyên mật khẩu cũ
                if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    tk.MatKhau = PasswordHelper.Hash(txtMatKhau.Text);
                }

                db.SaveChanges();
                MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachTaiKhoan(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật tài khoản:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();

            if (DangNhap.TaiKhoanHienTai?.TenDangNhap.Equals(tenDN, StringComparison.OrdinalIgnoreCase) == true)
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản [{tenDN}]?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new GymDbContext();
                if (db.DangKyGois.Any(x => x.NguoiTao == tenDN))
                {
                    MessageBox.Show("Tài khoản này đã lập phiếu đăng ký gói tập nên không thể xóa!\nBạn có thể bỏ chọn 'Đang hoạt động' rồi bấm Cập nhật để khóa tài khoản.", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDN);
                if (tk != null)
                {
                    db.TaiKhoans.Remove(tk);
                    db.SaveChanges();
                    MessageBox.Show("Đã xóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiNhapLieu();
                    TaiDanhSachTaiKhoan(txtTimKiem.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa tài khoản:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTaiKhoan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string tenDN = dgvTaiKhoan.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";

            using var db = new GymDbContext();
            var tk = db.TaiKhoans.FirstOrDefault(x => x.TenDangNhap == tenDN);
            if (tk == null) return;

            txtTenDangNhap.Text = tk.TenDangNhap;
            txtTenDangNhap.ReadOnly = true;
            txtTenDangNhap.BackColor = Color.FromArgb(248, 250, 252);

            txtMatKhau.Clear();
            lblMatKhau.Text = "Mật khẩu mới (để trống nếu giữ cũ)";
            txtMatKhau.PlaceholderText = "Để trống nếu không đổi...";

            txtHoTen.Text = tk.HoTenNV;
            cboVaiTro.Text = tk.VaiTro;
            chkTrangThai.Checked = tk.TrangThai;

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnLamMoiForm_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiNhapLieu();
            TaiDanhSachTaiKhoan();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachTaiKhoan(txtTimKiem.Text);
        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachTaiKhoan(txtTimKiem.Text);
    }
}