using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Forms
{
    public partial class FrmHoiVien : Form
    {
        public FrmHoiVien()
        {
            InitializeComponent();
            TrangTriBang();
        }

        private void TrangTriBang()
        {
            dgvHoiVien.EnableHeadersVisualStyles = false;
            dgvHoiVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvHoiVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvHoiVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvHoiVien.ColumnHeadersHeight = 40;
            dgvHoiVien.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvHoiVien.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvHoiVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvHoiVien.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvHoiVien.RowTemplate.Height = 35;
            dgvHoiVien.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void FrmHoiVien_Resize(object? sender, EventArgs e)
        {
            pnlGrid.Left = pnlForm.Right + 18;
            pnlGrid.Width = this.ClientSize.Width - pnlForm.Width - 18;
            dgvHoiVien.Location = new Point(18, 58);
            dgvHoiVien.Size = new Size(pnlGrid.ClientSize.Width - 36, pnlGrid.ClientSize.Height - 76);
        }

        private void FrmHoiVien_Load(object? sender, EventArgs e)
        {
            FrmHoiVien_Resize(sender, e);
            LamMoiNhapLieu();
            TaiDanhSachHoiVien();
        }

        private string TaoMaHoiVienMoi()
        {
            using var db = new GymDbContext();
            var maCuoi = db.HoiViens
                .OrderByDescending(x => x.MaHV)
                .Select(x => x.MaHV)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(maCuoi) || maCuoi.Length < 3)
                return "HV001";

            if (int.TryParse(maCuoi.Substring(2), out int so))
                return $"HV{(so + 1):D3}";

            return $"HV{DateTime.Now:HHmmss}";
        }

        private void LamMoiNhapLieu()
        {
            txtMaHV.Text = TaoMaHoiVienMoi();
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            txtSDT.Clear();
            cboLoaiNguoi.SelectedIndex = 0;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtHoTen.Focus();
        }

        private void TaiDanhSachHoiVien(string tuKhoa = "")
        {
            try
            {
                using var db = new GymDbContext();
                var query = db.HoiViens.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.Trim().ToLower();
                    query = query.Where(x =>
                        x.MaHV.ToLower().Contains(tuKhoa) ||
                        x.HoTen.ToLower().Contains(tuKhoa) ||
                        (x.SoDienThoai != null && x.SoDienThoai.Contains(tuKhoa)));
                }

                var danhSach = query
                    .OrderBy(x => x.MaHV)
                    .Select(x => new
                    {
                        x.MaHV,
                        x.HoTen,
                        x.GioiTinh,
                        NgaySinh = x.NgaySinh.HasValue ? x.NgaySinh.Value.ToString("dd/MM/yyyy") : "",
                        x.SoDienThoai,
                        x.LoaiNguoi
                    })
                    .ToList();

                dgvHoiVien.DataSource = danhSach;

                if (dgvHoiVien.Columns.Count >= 6)
                {
                    dgvHoiVien.Columns[0].HeaderText = "Mã HV";
                    dgvHoiVien.Columns[1].HeaderText = "Họ và tên";
                    dgvHoiVien.Columns[2].HeaderText = "Giới tính";
                    dgvHoiVien.Columns[3].HeaderText = "Ngày sinh";
                    dgvHoiVien.Columns[4].HeaderText = "Số điện thoại";
                    dgvHoiVien.Columns[5].HeaderText = "Loại người";

                    dgvHoiVien.Columns[0].FillWeight = 12;
                    dgvHoiVien.Columns[1].FillWeight = 28;
                    dgvHoiVien.Columns[2].FillWeight = 12;
                    dgvHoiVien.Columns[3].FillWeight = 16;
                    dgvHoiVien.Columns[4].FillWeight = 18;
                    dgvHoiVien.Columns[5].FillWeight = 14;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách hội viên:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên hội viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            return true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;

            try
            {
                using var db = new GymDbContext();
                string maHV = txtMaHV.Text.Trim();

                if (db.HoiViens.Any(x => x.MaHV == maHV))
                    maHV = TaoMaHoiVienMoi();

                var hv = new HoiVien
                {
                    MaHV = maHV,
                    HoTen = txtHoTen.Text.Trim(),
                    GioiTinh = cboGioiTinh.Text,
                    NgaySinh = DateOnly.FromDateTime(dtpNgaySinh.Value),
                    SoDienThoai = txtSDT.Text.Trim(),
                    LoaiNguoi = cboLoaiNguoi.Text
                };

                db.HoiViens.Add(hv);
                db.SaveChanges();

                MessageBox.Show("Thêm hội viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachHoiVien(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm hội viên:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;

            try
            {
                using var db = new GymDbContext();
                var hv = db.HoiViens.FirstOrDefault(x => x.MaHV == txtMaHV.Text.Trim());
                if (hv == null)
                {
                    MessageBox.Show("Không tìm thấy hội viên cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                hv.HoTen = txtHoTen.Text.Trim();
                hv.GioiTinh = cboGioiTinh.Text;
                hv.NgaySinh = DateOnly.FromDateTime(dtpNgaySinh.Value);
                hv.SoDienThoai = txtSDT.Text.Trim();
                hv.LoaiNguoi = cboLoaiNguoi.Text;

                db.SaveChanges();
                MessageBox.Show("Cập nhật thông tin hội viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachHoiVien(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật hội viên:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maHV = txtMaHV.Text.Trim();
            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa hội viên [{maHV}]?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new GymDbContext();
                if (db.DangKyGois.Any(x => x.MaHV == maHV) || db.DiemDanhs.Any(x => x.MaHV == maHV))
                {
                    MessageBox.Show("Không thể xóa hội viên đã có lịch sử đăng ký gói hoặc điểm danh!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var hv = db.HoiViens.FirstOrDefault(x => x.MaHV == maHV);
                if (hv != null)
                {
                    db.HoiViens.Remove(hv);
                    db.SaveChanges();
                    MessageBox.Show("Đã xóa hội viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiNhapLieu();
                    TaiDanhSachHoiVien(txtTimKiem.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa hội viên:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHoiVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHoiVien.Rows[e.RowIndex];

            txtMaHV.Text = row.Cells[0].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells[1].Value?.ToString() ?? "";
            cboGioiTinh.Text = row.Cells[2].Value?.ToString() ?? "Nam";

            if (DateTime.TryParseExact(row.Cells[3].Value?.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ns))
                dtpNgaySinh.Value = ns;

            txtSDT.Text = row.Cells[4].Value?.ToString() ?? "";
            cboLoaiNguoi.Text = row.Cells[5].Value?.ToString() ?? "HoiVien";

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnLamMoiForm_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiNhapLieu();
            TaiDanhSachHoiVien();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachHoiVien(txtTimKiem.Text);
        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachHoiVien(txtTimKiem.Text);
    }
}