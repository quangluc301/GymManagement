using GymManagement.Data;
using Microsoft.EntityFrameworkCore;
using GymManagement.Utils;

namespace GymManagement.Forms
{
    public partial class TrangChu : Form
    {
        private Button? _nutDangChon;

        public TrangChu()
        {
            InitializeComponent();
            TrangTriBang();
        }

        private void TrangTriBang()
        {
            dgvGanDay.Anchor = AnchorStyles.None;
            dgvGanDay.Location = new Point(21, 75);
            dgvGanDay.Size = new Size(pnlRecentBox.ClientSize.Width - 42, pnlRecentBox.ClientSize.Height - 95);
            dgvGanDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            dgvGanDay.EnableHeadersVisualStyles = false;
            dgvGanDay.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvGanDay.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvGanDay.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvGanDay.ColumnHeadersHeight = 42;
            dgvGanDay.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvGanDay.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvGanDay.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvGanDay.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgvGanDay.RowTemplate.Height = 36;
            dgvGanDay.GridColor = Color.FromArgb(226, 232, 240);
        }

        private void TrangChu_Load(object? sender, EventArgs e)
        {
            _nutDangChon = btnMenuTongQuan;
            lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

            var tk = DangNhap.TaiKhoanHienTai;
            if (tk != null)
            {
                lblNguoiDung.Text = $"Xin chào, {tk.HoTenNV} ({tk.VaiTro})";
                btnMenuTaiKhoan.Visible = tk.VaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            }

            TaiDuLieuTongQuan();
        }

        private void TaiDuLieuTongQuan()
        {
            try
            {
                using var db = new GymDbContext();
                var homNay = DateTime.Today;

                int tongHoiVien = db.HoiViens.Count();
                int goiConHan = db.DangKyGois.Count(x => x.NgayHetHan >= DateOnly.FromDateTime(homNay));
                int checkInHomNay = db.DiemDanhs.Count(x => x.ThoiGianCheckIn >= homNay && x.TrangThaiCheckIn == "Hợp lệ");
                decimal tongDoanhThu = db.DangKyGois.Sum(x => (decimal?)x.ThanhTien) ?? 0;

                lblCardHVValue.Text = tongHoiVien.ToString("N0");
                lblCardGTValue.Text = goiConHan.ToString("N0");
                lblCardCIValue.Text = checkInHomNay.ToString("N0");
                lblCardDTValue.Text = $"{tongDoanhThu:N0} đ";

                var lichSu = db.DiemDanhs
                    .Include(x => x.HoiVien)
                    .OrderByDescending(x => x.ThoiGianCheckIn)
                    .Take(15)
                    .Select(x => new
                    {
                        MaHV = x.MaHV,
                        HoTen = x.HoiVien != null ? x.HoiVien.HoTen : "",
                        ThoiGian = x.ThoiGianCheckIn.ToString("dd/MM/yyyy HH:mm"),
                        TrangThai = x.TrangThaiCheckIn,
                        GhiChu = x.GhiChu
                    })
                    .ToList();

                dgvGanDay.DataSource = lichSu;

                if (dgvGanDay.Columns.Count >= 5)
                {
                    dgvGanDay.Columns[0].HeaderText = "Mã HV";
                    dgvGanDay.Columns[1].HeaderText = "Họ tên hội viên";
                    dgvGanDay.Columns[2].HeaderText = "Thời gian Check-in";
                    dgvGanDay.Columns[3].HeaderText = "Trạng thái";
                    dgvGanDay.Columns[4].HeaderText = "Ghi chú";

                    dgvGanDay.Columns[0].FillWeight = 12;
                    dgvGanDay.Columns[1].FillWeight = 26;
                    dgvGanDay.Columns[2].FillWeight = 22;
                    dgvGanDay.Columns[3].FillWeight = 16;
                    dgvGanDay.Columns[4].FillWeight = 24;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ValidationHelper.loiTaiDuLieuTongQuan + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (_nutDangChon != null)
            {
                _nutDangChon.BackColor = Color.FromArgb(15, 23, 42);
                _nutDangChon.ForeColor = Color.FromArgb(203, 213, 225);
                _nutDangChon.Font = new Font("Segoe UI", 10.5F);
            }

            _nutDangChon = btn;
            btn.BackColor = Color.FromArgb(37, 99, 235);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            if (btn == btnMenuTongQuan)
            {
                lblPageTitle.Text = "Tổng quan";
                HienThiManHinhCon(pnlDashboard);
                TaiDuLieuTongQuan();
            }
            else if (btn == btnMenuHoiVien)
            {
                lblPageTitle.Text = "Quản lý hội viên";
                MoFormCon(new FrmHoiVien());
            }
            else if (btn == btnMenuGoiTap)
            {
                lblPageTitle.Text = "Gói tập";
                MoFormCon(new FrmGoiTap());
            }
            else if (btn == btnMenuDangKyGoi)
            {
                lblPageTitle.Text = "Đăng ký gói tập";
                MoFormCon(new FrmDangKyGoi());
            }
            else if (btn == btnMenuDiemDanh)
            {
                lblPageTitle.Text = "Điểm danh Check-in";
                MoFormCon(new FrmDiemDanh());
            }
            else if (btn == btnMenuTaiKhoan)
            {
                lblPageTitle.Text = "Quản lý tài khoản";
                MoFormCon(new FrmTaiKhoan());
            }
        }

        private void MoFormCon(Form formCon)
        {
            pnlMainContent.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(formCon);
            formCon.Show();
        }

        private void HienThiManHinhCon(Control control)
        {
            pnlMainContent.Controls.Clear();
            pnlMainContent.Controls.Add(control);
            control.Dock = DockStyle.Fill;
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            TaiDuLieuTongQuan();
        }

        private void timerClock_Tick(object? sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            var xacNhan = MessageBox.Show(ValidationHelper.dangXuat, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.Yes)
            {
                DangNhap.DangXuat();
                this.Close();
            }
        }
    }
}