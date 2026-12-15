using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Utils;

namespace GymManagement.Forms
{
    public partial class FrmDangKyGoi : Form
    {
        private List<GoiTap> _danhSachGoi = new();
        private bool _dangNapDuLieu = false;

        public FrmDangKyGoi()
        {
            InitializeComponent();
            TrangTriBang();
        }

        private void TrangTriBang()
        {
            dgvDangKy.EnableHeadersVisualStyles = false;
            dgvDangKy.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvDangKy.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvDangKy.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvDangKy.ColumnHeadersHeight = 40;
            dgvDangKy.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvDangKy.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvDangKy.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvDangKy.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvDangKy.RowTemplate.Height = 35;
            dgvDangKy.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void FrmDangKyGoi_Resize(object? sender, EventArgs e)
        {
            pnlGrid.Left = pnlForm.Right + 18;
            pnlGrid.Width = this.ClientSize.Width - pnlForm.Width - 18;
            dgvDangKy.Location = new Point(18, 58);
            dgvDangKy.Size = new Size(pnlGrid.ClientSize.Width - 36, pnlGrid.ClientSize.Height - 76);
        }

        private void FrmDangKyGoi_Load(object? sender, EventArgs e)
        {
            FrmDangKyGoi_Resize(sender, e);
            TaiDuLieuComboBox();
            LamMoiNhapLieu();
            TaiDanhSachDangKy();
        }

        private void TaiDuLieuComboBox()
        {
            _dangNapDuLieu = true;
            try
            {
                using var db = new GymDbContext();

                var dsHoiVien = db.HoiViens
                    .OrderBy(x => x.HoTen)
                    .Select(x => new
                    {
                        x.MaHV,
                        HienThi = $"{x.MaHV} - {x.HoTen} ({x.SoDienThoai})"
                    })
                    .ToList();

                cboHoiVien.DataSource = dsHoiVien;
                cboHoiVien.DisplayMember = "HienThi";
                cboHoiVien.ValueMember = "MaHV";

                _danhSachGoi = db.GoiTaps.OrderBy(x => x.MaGoi).ToList();
                var dsGoiHienThi = _danhSachGoi.Select(x => new
                {
                    x.MaGoi,
                    HienThi = $"{x.TenGoi} ({x.ThoiHanNgay} ngày - {x.GiaTien:N0} đ)"
                }).ToList();

                cboGoiTap.DataSource = dsGoiHienThi;
                cboGoiTap.DisplayMember = "HienThi";
                cboGoiTap.ValueMember = "MaGoi";
            }
            finally
            {
                _dangNapDuLieu = false;
            }
        }

        private void TinhNgayKetThucVaGia()
        {
            if (_dangNapDuLieu || cboGoiTap.SelectedValue == null) return;
            if (!int.TryParse(cboGoiTap.SelectedValue.ToString(), out int maGoi)) return;

            var goi = _danhSachGoi.FirstOrDefault(x => x.MaGoi == maGoi);
            if (goi == null) return;

            dtpNgayKetThuc.Value = dtpNgayBatDau.Value.Date.AddDays(goi.ThoiHanNgay);
            numTongTien.Value = Math.Clamp(goi.GiaTien, numTongTien.Minimum, numTongTien.Maximum);
        }

        private void cboGoiTap_SelectedIndexChanged(object? sender, EventArgs e) => TinhNgayKetThucVaGia();
        private void dtpNgayBatDau_ValueChanged(object? sender, EventArgs e) => TinhNgayKetThucVaGia();

        private void LamMoiNhapLieu()
        {
            txtMaDK.Text = "Tự động tạo";
            if (cboHoiVien.Items.Count > 0) cboHoiVien.SelectedIndex = 0;
            if (cboGoiTap.Items.Count > 0) cboGoiTap.SelectedIndex = 0;
            dtpNgayBatDau.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;

            TinhNgayKetThucVaGia();

            btnDangKy.Enabled = true;
            btnCapNhat.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void TaiDanhSachDangKy(string tuKhoa = "")
        {
            try
            {
                using var db = new GymDbContext();
                var homNay = DateOnly.FromDateTime(DateTime.Today);

                var query = from dk in db.DangKyGois
                            join hv in db.HoiViens on dk.MaHV equals hv.MaHV
                            join gt in db.GoiTaps on dk.MaGoi equals gt.MaGoi
                            select new
                            {
                                dk.MaDK,
                                dk.MaHV,
                                hv.HoTen,
                                gt.TenGoi,
                                dk.NgayBatDau,
                                dk.NgayHetHan,
                                dk.ThanhTien,
                                dk.TrangThaiThe,
                                dk.NguoiTao
                            };

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    tuKhoa = tuKhoa.Trim().ToLower();
                    query = query.Where(x =>
                        x.MaHV.ToLower().Contains(tuKhoa) ||
                        x.HoTen.ToLower().Contains(tuKhoa) ||
                        x.TenGoi.ToLower().Contains(tuKhoa));
                }

                var danhSach = query
                    .OrderByDescending(x => x.MaDK)
                    .ToList()
                    .Select(x => new
                    {
                        x.MaDK,
                        HoiVien = $"{x.MaHV} - {x.HoTen}",
                        x.TenGoi,
                        NgayBatDau = x.NgayBatDau.ToString("dd/MM/yyyy"),
                        NgayHetHan = x.NgayHetHan.ToString("dd/MM/yyyy"),
                        ThanhTien = x.ThanhTien.ToString("N0") + " đ",
                        TrangThaiThe = (x.TrangThaiThe == "Đang hoạt động" && x.NgayHetHan < homNay) ? "Hết hạn" : x.TrangThaiThe,
                        x.NguoiTao
                    })
                    .ToList();

                dgvDangKy.DataSource = danhSach;

                if (dgvDangKy.Columns.Count >= 8)
                {
                    dgvDangKy.Columns[0].HeaderText = "Mã ĐK";
                    dgvDangKy.Columns[1].HeaderText = "Hội viên";
                    dgvDangKy.Columns[2].HeaderText = "Gói tập";
                    dgvDangKy.Columns[3].HeaderText = "Ngày BĐ";
                    dgvDangKy.Columns[4].HeaderText = "Hết hạn";
                    dgvDangKy.Columns[5].HeaderText = "Thành tiền";
                    dgvDangKy.Columns[6].HeaderText = "Trạng thái thẻ";
                    dgvDangKy.Columns[7].HeaderText = "Nhân viên";

                    dgvDangKy.Columns[0].FillWeight = 8;
                    dgvDangKy.Columns[1].FillWeight = 22;
                    dgvDangKy.Columns[2].FillWeight = 18;
                    dgvDangKy.Columns[3].FillWeight = 12;
                    dgvDangKy.Columns[4].FillWeight = 12;
                    dgvDangKy.Columns[5].FillWeight = 14;
                    dgvDangKy.Columns[6].FillWeight = 14;
                    dgvDangKy.Columns[7].FillWeight = 12;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiTaiDuLieuDangKy + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangKy_Click(object? sender, EventArgs e)
        {
            if (cboHoiVien.SelectedValue == null || cboGoiTap.SelectedValue == null)
            {
                MessageBox.Show(ValidationHelper.chonHoiVienVaGoiTap, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpNgayKetThuc.Value.Date < dtpNgayBatDau.Value.Date)
            {
                MessageBox.Show(ValidationHelper.ngayHetHanKhongHopLe, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var dk = new DangKyGoi
                {
                    MaHV = cboHoiVien.SelectedValue.ToString()!,
                    MaGoi = Convert.ToInt32(cboGoiTap.SelectedValue),
                    NgayBatDau = DateOnly.FromDateTime(dtpNgayBatDau.Value),
                    NgayHetHan = DateOnly.FromDateTime(dtpNgayKetThuc.Value),
                    ThanhTien = numTongTien.Value,
                    TrangThaiThe = cboTrangThai.Text,
                    NguoiTao = DangNhap.TaiKhoanHienTai?.TenDangNhap ?? "Admin"
                };

                db.DangKyGois.Add(dk);
                db.SaveChanges();

                MessageBox.Show(ValidationHelper.dangKyThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                HienThiTheQR(dk.MaHV);

                LamMoiNhapLieu();
                TaiDanhSachDangKy(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiTaiDuLieuDangKy + (ex.InnerException?.Message ?? ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDK.Text.Trim(), out int maDK)) return;

            try
            {
                using var db = new GymDbContext();
                var dk = db.DangKyGois.FirstOrDefault(x => x.MaDK == maDK);
                if (dk == null) return;

                dk.MaHV = cboHoiVien.SelectedValue?.ToString() ?? dk.MaHV;
                dk.MaGoi = Convert.ToInt32(cboGoiTap.SelectedValue);
                dk.NgayBatDau = DateOnly.FromDateTime(dtpNgayBatDau.Value);
                dk.NgayHetHan = DateOnly.FromDateTime(dtpNgayKetThuc.Value);
                dk.ThanhTien = numTongTien.Value;
                dk.TrangThaiThe = cboTrangThai.Text;

                db.SaveChanges();
                MessageBox.Show(ValidationHelper.capnNhatThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiNhapLieu();
                TaiDanhSachDangKy(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiCapNhatDangKyGoiTap + (ex.InnerException?.Message ?? ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDK.Text.Trim(), out int maDK)) return;

            var confirm = MessageBox.Show(ValidationHelper.xacNhanXoa + maDK, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new GymDbContext();
                var dk = db.DangKyGois.FirstOrDefault(x => x.MaDK == maDK);
                if (dk != null)
                {
                    db.DangKyGois.Remove(dk);
                    db.SaveChanges();
                    MessageBox.Show(ValidationHelper.xoa + maDK, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiNhapLieu();
                    TaiDanhSachDangKy(txtTimKiem.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiXoaDangKyGoiTap + (ex.InnerException?.Message ?? ex.Message), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDangKy_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!int.TryParse(dgvDangKy.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int maDK)) return;

            using var db = new GymDbContext();
            var dk = db.DangKyGois.FirstOrDefault(x => x.MaDK == maDK);
            if (dk == null) return;

            _dangNapDuLieu = true;
            try
            {
                txtMaDK.Text = dk.MaDK.ToString();
                cboHoiVien.SelectedValue = dk.MaHV;
                cboGoiTap.SelectedValue = dk.MaGoi;
                dtpNgayBatDau.Value = dk.NgayBatDau.ToDateTime(TimeOnly.MinValue);
                dtpNgayKetThuc.Value = dk.NgayHetHan.ToDateTime(TimeOnly.MinValue);
                numTongTien.Value = Math.Clamp(dk.ThanhTien, numTongTien.Minimum, numTongTien.Maximum);
                cboTrangThai.Text = dk.TrangThaiThe ?? "Đang hoạt động";
            }
            finally
            {
                _dangNapDuLieu = false;
            }

            btnDangKy.Enabled = false;
            btnCapNhat.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnLamMoiForm_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDuLieuComboBox();
            LamMoiNhapLieu();
            TaiDanhSachDangKy();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachDangKy(txtTimKiem.Text);
        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachDangKy(txtTimKiem.Text);

        private void HienThiTheQR(string maHV)
        {
            using var db = new GymDbContext();
            var hv = db.HoiViens.FirstOrDefault(x => x.MaHV == maHV);
            if (hv == null) return;

            Bitmap theQr = QrHelper.TaoTheHoiVien(hv.MaHV, hv.HoTen);

            using var frm = new Form
            {
                Text = $"Thẻ QR Hội Viên - {hv.HoTen} ({hv.MaHV})",
                Size = new Size(370, 490),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var pic = new PictureBox
            {
                Image = theQr,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(16, 12),
                Size = new Size(320, 390)
            };

            var btnLuu = new Button
            {
                Text = "💾 Lưu ảnh thẻ QR (.PNG)",
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(16, 408),
                Size = new Size(320, 36),
                Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += (s, ev) =>
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "PNG Image|*.png",
                    FileName = $"TheQR_{hv.MaHV}.png"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    theQr.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show(ValidationHelper.luuAnhQR, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            frm.Controls.Add(pic);
            frm.Controls.Add(btnLuu);
            frm.ShowDialog();
            theQr.Dispose();
        }
    }
}