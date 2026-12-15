using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Forms
{
    public partial class FrmGoiTap : Form
    {
        private bool _laAdmin = false;

        public FrmGoiTap()
        {
            InitializeComponent();
            TrangTriBang();
        }

        private void TrangTriBang()
        {
            dgvGoiTap.EnableHeadersVisualStyles = false;
            dgvGoiTap.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvGoiTap.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvGoiTap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvGoiTap.ColumnHeadersHeight = 40;
            dgvGoiTap.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvGoiTap.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvGoiTap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvGoiTap.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvGoiTap.RowTemplate.Height = 35;
            dgvGoiTap.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void FrmGoiTap_Resize(object? sender, EventArgs e)
        {
            pnlGrid.Left = pnlForm.Right + 18;
            pnlGrid.Width = this.ClientSize.Width - pnlForm.Width - 18;
            dgvGoiTap.Location = new Point(18, 58);
            dgvGoiTap.Size = new Size(pnlGrid.ClientSize.Width - 36, pnlGrid.ClientSize.Height - 76);
        }

        private void FrmGoiTap_Load(object? sender, EventArgs e)
        {
            FrmGoiTap_Resize(sender, e);

            var tk = DangNhap.TaiKhoanHienTai;
            _laAdmin = tk != null && tk.VaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            // Nhân viên chỉ được xem danh sách và chi tiết gói tập
            if (!_laAdmin)
            {
                txtTenGoi.ReadOnly = true;
                numThoiHan.Enabled = false;
                numGiaTien.Enabled = false;
                txtMoTa.ReadOnly = true;
                btnThem.Visible = false;
                btnSua.Visible = false;
                btnXoa.Visible = false;
                btnLamMoiForm.Visible = false;
                lblFormTitle.Text = "Chi tiết gói tập (Chế độ xem)";
            }

            LamMoiNhapLieu();
            TaiDanhSachGoiTap();
        }

        private void LamMoiNhapLieu()
        {
            txtMaGoi.Text = "(Tự động tạo)";
            txtTenGoi.Clear();
            numThoiHan.Value = 30;
            numGiaTien.Value = 500000;
            txtMoTa.Clear();

            if (_laAdmin)
            {
                btnThem.Enabled = true;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                txtTenGoi.Focus();
            }
        }

        private void TaiDanhSachGoiTap(string tuKhoa = "")
        {
            try
            {
                using var db = new GymDbContext();
                var query = db.GoiTaps.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.Trim().ToLower();
                    query = query.Where(x =>
                        x.MaGoi.ToString().Contains(tuKhoa) ||
                        x.TenGoi.ToLower().Contains(tuKhoa));
                }

                var danhSach = query
                    .OrderBy(x => x.MaGoi)
                    .Select(x => new
                    {
                        x.MaGoi,
                        x.TenGoi,
                        x.ThoiHanNgay,
                        GiaTienHienThi = x.GiaTien.ToString("N0") + " đ",
                        x.MoTa
                    })
                    .ToList();

                dgvGoiTap.DataSource = danhSach;

                if (dgvGoiTap.Columns.Count >= 5)
                {
                    dgvGoiTap.Columns[0].HeaderText = "Mã gói";
                    dgvGoiTap.Columns[1].HeaderText = "Tên gói tập";
                    dgvGoiTap.Columns[2].HeaderText = "Thời hạn (ngày)";
                    dgvGoiTap.Columns[3].HeaderText = "Giá tiền";
                    dgvGoiTap.Columns[4].HeaderText = "Mô tả";

                    dgvGoiTap.Columns[0].FillWeight = 12;
                    dgvGoiTap.Columns[1].FillWeight = 25;
                    dgvGoiTap.Columns[2].FillWeight = 16;
                    dgvGoiTap.Columns[3].FillWeight = 18;
                    dgvGoiTap.Columns[4].FillWeight = 29;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách gói tập:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtTenGoi.Text))
            {
                MessageBox.Show("Vui lòng nhập tên gói tập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenGoi.Focus();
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
                var gt = new GoiTap
                {
                    TenGoi = txtTenGoi.Text.Trim(),
                    ThoiHanNgay = (int)numThoiHan.Value,
                    GiaTien = numGiaTien.Value,
                    MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim()
                };

                db.GoiTaps.Add(gt);
                db.SaveChanges();

                MessageBox.Show("Thêm gói tập mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachGoiTap(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm gói tập:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;
            if (!int.TryParse(txtMaGoi.Text.Trim(), out int maGoi)) return;

            try
            {
                using var db = new GymDbContext();
                var gt = db.GoiTaps.FirstOrDefault(x => x.MaGoi == maGoi);
                if (gt == null)
                {
                    MessageBox.Show("Không tìm thấy gói tập cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                gt.TenGoi = txtTenGoi.Text.Trim();
                gt.ThoiHanNgay = (int)numThoiHan.Value;
                gt.GiaTien = numGiaTien.Value;
                gt.MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim();

                db.SaveChanges();
                MessageBox.Show("Cập nhật gói tập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachGoiTap(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật gói tập:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaGoi.Text.Trim(), out int maGoi)) return;

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa gói tập mã [{maGoi}]?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new GymDbContext();
                if (db.DangKyGois.Any(x => x.MaGoi == maGoi))
                {
                    MessageBox.Show("Không thể xóa gói tập đã có hội viên đăng ký!", "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var gt = db.GoiTaps.FirstOrDefault(x => x.MaGoi == maGoi);
                if (gt != null)
                {
                    db.GoiTaps.Remove(gt);
                    db.SaveChanges();
                    MessageBox.Show("Đã xóa gói tập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiNhapLieu();
                    TaiDanhSachGoiTap(txtTimKiem.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa gói tập:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvGoiTap_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvGoiTap.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int maGoi)) return;

            using var db = new GymDbContext();
            var gt = db.GoiTaps.FirstOrDefault(x => x.MaGoi == maGoi);
            if (gt == null) return;

            txtMaGoi.Text = gt.MaGoi.ToString();
            txtTenGoi.Text = gt.TenGoi;
            numThoiHan.Value = Math.Clamp(gt.ThoiHanNgay, (int)numThoiHan.Minimum, (int)numThoiHan.Maximum);
            numGiaTien.Value = Math.Clamp(gt.GiaTien, numGiaTien.Minimum, numGiaTien.Maximum);
            txtMoTa.Text = gt.MoTa ?? "";

            if (_laAdmin)
            {
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnLamMoiForm_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiNhapLieu();
            TaiDanhSachGoiTap();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachGoiTap(txtTimKiem.Text);
        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachGoiTap(txtTimKiem.Text);
    }
}