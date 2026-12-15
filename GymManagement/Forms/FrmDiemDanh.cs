using AForge.Video;
using AForge.Video.DirectShow;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Utils;
using System.Media;
using ZXing;
using ZXing.Windows.Compatibility;

namespace GymManagement.Forms
{
    public partial class FrmDiemDanh : Form
    {
        private int _maDDDangChon = 0;
        private readonly System.Windows.Forms.Timer _timerDongHo = new();
        private readonly System.Windows.Forms.Timer _timerQuetQR = new();

        private FilterInfoCollection? _danhSachCam;
        private VideoCaptureDevice? _videoSource;
        private readonly object _frameLock = new();
        private Bitmap? _currentFrame;
        private string _maVuaQuet = "";
        private DateTime _thoiDiemVuaQuet = DateTime.MinValue;

        public FrmDiemDanh()
        {
            InitializeComponent();
            TrangTriBang();

            _timerDongHo.Interval = 1000;
            _timerDongHo.Tick += (s, e) => txtThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            _timerDongHo.Start();

            _timerQuetQR.Interval = 250;
            _timerQuetQR.Tick += TimerQuetQR_Tick;
        }

        private void TrangTriBang()
        {
            dgvDiemDanh.EnableHeadersVisualStyles = false;
            dgvDiemDanh.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvDiemDanh.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvDiemDanh.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvDiemDanh.ColumnHeadersHeight = 40;
            dgvDiemDanh.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvDiemDanh.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvDiemDanh.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvDiemDanh.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvDiemDanh.RowTemplate.Height = 35;
            dgvDiemDanh.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void FrmDiemDanh_Resize(object? sender, EventArgs e)
        {
            pnlGrid.Left = pnlForm.Right + 18;
            pnlGrid.Width = this.ClientSize.Width - pnlForm.Width - 18;
            dgvDiemDanh.Location = new Point(18, 58);
            dgvDiemDanh.Size = new Size(pnlGrid.ClientSize.Width - 36, pnlGrid.ClientSize.Height - 76);
        }

        private void FrmDiemDanh_Load(object? sender, EventArgs e)
        {
            FrmDiemDanh_Resize(sender, e);
            txtThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            TaiDanhSachCamera();
            LamMoiNhapLieu();
            TaiDanhSachDiemDanh();
        }

        private void TaiDanhSachCamera()
        {
            try
            {
                _danhSachCam = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                cboCamera.Items.Clear();
                foreach (FilterInfo cam in _danhSachCam)
                {
                    cboCamera.Items.Add(cam.Name);
                }

                if (cboCamera.Items.Count > 0)
                {
                    cboCamera.SelectedIndex = 0;
                    btnBatCam.Enabled = true;
                }
                else
                {
                    cboCamera.Items.Add("Không tìm thấy Camera");
                    cboCamera.SelectedIndex = 0;
                    btnBatCam.Enabled = false;
                }
            }
            catch
            {
                btnBatCam.Enabled = false;
            }
        }

        private void btnBatCam_Click(object? sender, EventArgs e)
        {
            if (_videoSource != null && _videoSource.IsRunning)
            {
                TatCamera();
                return;
            }

            if (_danhSachCam == null || _danhSachCam.Count == 0 || cboCamera.SelectedIndex < 0) return;

            try
            {
                _videoSource = new VideoCaptureDevice(_danhSachCam[cboCamera.SelectedIndex].MonikerString);
                _videoSource.NewFrame += VideoSource_NewFrame;
                _videoSource.Start();
                _timerQuetQR.Start();

                btnBatCam.Text = "⏹ Tắt Cam";
                btnBatCam.BackColor = Color.FromArgb(220, 38, 38);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở Camera:\n{ex.Message}", "Lỗi Camera", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                var frame = (Bitmap)eventArgs.Frame.Clone();
                lock (_frameLock)
                {
                    _currentFrame?.Dispose();
                    _currentFrame = (Bitmap)frame.Clone();
                }

                if (picCamera.IsHandleCreated)
                {
                    picCamera.BeginInvoke(() =>
                    {
                        var oldImg = picCamera.Image;
                        picCamera.Image = frame;
                        oldImg?.Dispose();
                    });
                }
                else
                {
                    frame.Dispose();
                }
            }
            catch { }
        }

        private void TimerQuetQR_Tick(object? sender, EventArgs e)
        {
            Bitmap? snapshot = null;
            lock (_frameLock)
            {
                if (_currentFrame != null)
                {
                    snapshot = (Bitmap)_currentFrame.Clone();
                }
            }

            if (snapshot == null) return;

            try
            {
                var reader = new BarcodeReader
                {
                    AutoRotate = true,
                    Options = new ZXing.Common.DecodingOptions
                    {
                        PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
                        TryHarder = true
                    }
                };

                var result = reader.Decode(snapshot);
                if (result != null && !string.IsNullOrWhiteSpace(result.Text))
                {
                    string maQuetDuoc = result.Text.Trim();

                    if (maQuetDuoc.Equals(_maVuaQuet, StringComparison.OrdinalIgnoreCase) &&
                        (DateTime.Now - _thoiDiemVuaQuet).TotalSeconds < 5)
                    {
                        return;
                    }

                    _maVuaQuet = maQuetDuoc;
                    _thoiDiemVuaQuet = DateTime.Now;
                    SystemSounds.Beep.Play();

                    txtMaHV.Text = maQuetDuoc;
                    ThucHienDiemDanh(maQuetDuoc, "Quét mã QR");
                }
            }
            catch { }
            finally
            {
                snapshot.Dispose();
            }
        }

        private void ThucHienDiemDanh(string maHoacSdt, string nguonDiemDanh)
        {
            string tuKhoa = maHoacSdt.Trim().ToLower();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show(ValidationHelper.nhapSoDienThoai, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHV.Focus();
                return;
            }

            try
            {
                using var db = new GymDbContext();
                var hv = db.HoiViens.FirstOrDefault(x =>
                    x.MaHV.ToLower() == tuKhoa ||
                    (x.SoDienThoai != null && x.SoDienThoai == tuKhoa));

                if (hv == null)
                {
                    pnlThongTinThe.BackColor = Color.FromArgb(254, 242, 242);
                    lblTenHoiVien.Text = $"Không tìm thấy: {maHoacSdt}";
                    lblTrangThaiThe.ForeColor = Color.FromArgb(220, 38, 38);
                    lblTrangThaiThe.Text = "✖ MÃ KHÔNG HỢP LỆ";
                    lblChiTietGoi.Text = "Không tồn tại hội viên khớp với mã vừa nhập/quét.";
                    txtMaHV.SelectAll();
                    txtMaHV.Focus();
                    return;
                }

                var homNay = DateOnly.FromDateTime(DateTime.Today);
                var goiMoiNhat = (from dk in db.DangKyGois
                                  join gt in db.GoiTaps on dk.MaGoi equals gt.MaGoi
                                  where dk.MaHV == hv.MaHV
                                  orderby dk.NgayHetHan descending
                                  select new
                                  {
                                      gt.TenGoi,
                                      dk.NgayHetHan,
                                      dk.TrangThaiThe
                                  }).FirstOrDefault();

                lblTenHoiVien.Text = $"{hv.MaHV} - {hv.HoTen}";

                bool theHopLe = goiMoiNhat != null &&
                                goiMoiNhat.NgayHetHan >= homNay &&
                                goiMoiNhat.TrangThaiThe != "Đã hủy";

                if (theHopLe)
                {
                    int soNgayConLai = goiMoiNhat!.NgayHetHan.DayNumber - homNay.DayNumber;
                    pnlThongTinThe.BackColor = Color.FromArgb(240, 253, 244);
                    lblTrangThaiThe.ForeColor = Color.FromArgb(22, 163, 74);
                    lblTrangThaiThe.Text = $"✔ HỢP LỆ (Còn {soNgayConLai} ngày)";
                    lblChiTietGoi.Text = $"Gói: {goiMoiNhat.TenGoi} | Hết hạn: {goiMoiNhat.NgayHetHan:dd/MM/yyyy}";
                }
                else
                {
                    pnlThongTinThe.BackColor = Color.FromArgb(254, 242, 242);
                    lblTrangThaiThe.ForeColor = Color.FromArgb(220, 38, 38);
                    lblTrangThaiThe.Text = "✖ THẺ HẾT HẠN / CHƯA ĐĂNG KÝ";
                    lblChiTietGoi.Text = goiMoiNhat == null
                        ? "Hội viên chưa đăng ký gói tập nào."
                        : $"Gói gần nhất: {goiMoiNhat.TenGoi} (Hết hạn {goiMoiNhat.NgayHetHan:dd/MM/yyyy})";

                    MessageBox.Show(
                        $"Hội viên {hv.HoTen} ({hv.MaHV}) đã HẾT HẠN GÓI TẬP hoặc chưa có gói!",
                        "Từ chối điểm danh",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMaHV.SelectAll();
                    txtMaHV.Focus();
                    return;
                }

                var dd = new DiemDanh
                {
                    MaHV = hv.MaHV,
                    ThoiGianCheckIn = DateTime.Now,
                    TrangThaiCheckIn = "Hợp lệ",
                    GhiChu = nguonDiemDanh
                };

                db.DiemDanhs.Add(dd);
                db.SaveChanges();

                txtMaHV.Clear();
                txtMaHV.Focus();
                TaiDanhSachDiemDanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi điểm danh:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMaHV_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            ThucHienDiemDanh(txtMaHV.Text, "Nhập mã thủ công");
        }

        private void btnCheckIn_Click(object? sender, EventArgs e)
        {
            ThucHienDiemDanh(txtMaHV.Text, "Nhập mã thủ công");
        }

        private void TatCamera()
        {
            _timerQuetQR.Stop();
            if (_videoSource != null && _videoSource.IsRunning)
            {
                _videoSource.SignalToStop();
                _videoSource.WaitForStop();
                _videoSource.NewFrame -= VideoSource_NewFrame;
            }

            lock (_frameLock)
            {
                _currentFrame?.Dispose();
                _currentFrame = null;
            }

            picCamera.Image?.Dispose();
            picCamera.Image = null;

            btnBatCam.Text = "📷 Bật Cam";
            btnBatCam.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void FrmDiemDanh_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _timerDongHo.Stop();
            TatCamera();
        }

        private void LamMoiNhapLieu()
        {
            _maDDDangChon = 0;
            _maVuaQuet = "";
            txtMaHV.Clear();
            btnXoa.Enabled = false;

            pnlThongTinThe.BackColor = Color.FromArgb(248, 250, 252);
            lblTenHoiVien.Text = "Hội viên: Chờ quét mã...";
            lblTrangThaiThe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTrangThaiThe.Text = "Trạng thái: --";
            lblChiTietGoi.Text = "Gói tập: --";
            txtMaHV.Focus();
        }

        private void TaiDanhSachDiemDanh()
        {
            try
            {
                using var db = new GymDbContext();
                var dauNgayHomNay = DateTime.Today;
                var cuoiNgayHomNay = dauNgayHomNay.AddDays(1);

                var query = from dd in db.DiemDanhs
                            join hv in db.HoiViens on dd.MaHV equals hv.MaHV
                            select new
                            {
                                dd.MaDD,
                                dd.MaHV,
                                hv.HoTen,
                                hv.SoDienThoai,
                                dd.ThoiGianCheckIn,
                                dd.TrangThaiCheckIn,
                                dd.GhiChu
                            };

                if (chkChiHomNay.Checked)
                {
                    query = query.Where(x => x.ThoiGianCheckIn >= dauNgayHomNay && x.ThoiGianCheckIn < cuoiNgayHomNay);
                }

                string tuKhoa = txtTimKiem.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query = query.Where(x =>
                        x.MaHV.ToLower().Contains(tuKhoa) ||
                        x.HoTen.ToLower().Contains(tuKhoa) ||
                        (x.SoDienThoai != null && x.SoDienThoai.Contains(tuKhoa)));
                }

                var danhSach = query
                    .OrderByDescending(x => x.ThoiGianCheckIn)
                    .ToList()
                    .Select(x => new
                    {
                        x.MaDD,
                        HoiVien = $"{x.MaHV} - {x.HoTen}",
                        x.SoDienThoai,
                        GioVao = x.ThoiGianCheckIn.ToString("dd/MM/yyyy HH:mm:ss"),
                        x.TrangThaiCheckIn,
                        x.GhiChu
                    })
                    .ToList();

                dgvDiemDanh.DataSource = danhSach;

                if (dgvDiemDanh.Columns.Count >= 6)
                {
                    dgvDiemDanh.Columns[0].HeaderText = "Mã ĐD";
                    dgvDiemDanh.Columns[1].HeaderText = "Hội viên";
                    dgvDiemDanh.Columns[2].HeaderText = "SĐT";
                    dgvDiemDanh.Columns[3].HeaderText = "Thời gian Check-in";
                    dgvDiemDanh.Columns[4].HeaderText = "Trạng thái";
                    dgvDiemDanh.Columns[5].HeaderText = "Hình thức";

                    dgvDiemDanh.Columns[0].FillWeight = 9;
                    dgvDiemDanh.Columns[1].FillWeight = 25;
                    dgvDiemDanh.Columns[2].FillWeight = 14;
                    dgvDiemDanh.Columns[3].FillWeight = 20;
                    dgvDiemDanh.Columns[4].FillWeight = 14;
                    dgvDiemDanh.Columns[5].FillWeight = 18;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử điểm danh:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_maDDDangChon <= 0) return;

            var confirm = MessageBox.Show($"Xóa lượt điểm danh mã [{_maDDDangChon}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var db = new GymDbContext();
                var dd = db.DiemDanhs.FirstOrDefault(x => x.MaDD == _maDDDangChon);
                if (dd != null)
                {
                    db.DiemDanhs.Remove(dd);
                    db.SaveChanges();
                    LamMoiNhapLieu();
                    TaiDanhSachDiemDanh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa lượt điểm danh:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDiemDanh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (int.TryParse(dgvDiemDanh.Rows[e.RowIndex].Cells[0].Value?.ToString(), out int maDD))
            {
                _maDDDangChon = maDD;
                btnXoa.Enabled = true;
            }
        }

        private void btnLamMoiForm_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiNhapLieu();
            TaiDanhSachDiemDanh();
        }

        private void chkChiHomNay_CheckedChanged(object? sender, EventArgs e) => TaiDanhSachDiemDanh();
        private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachDiemDanh();
        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => TaiDanhSachDiemDanh();
    }
}