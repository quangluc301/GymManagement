namespace GymManagement.Forms
{
    partial class FrmDiemDanh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlForm = new Panel();
            lblFormTitle = new Label();
            cboCamera = new ComboBox();
            btnBatCam = new Button();
            picCamera = new PictureBox();
            lblNhapMa = new Label();
            txtMaHV = new TextBox();
            btnCheckIn = new Button();
            pnlThongTinThe = new Panel();
            lblTenHoiVien = new Label();
            lblTrangThaiThe = new Label();
            lblChiTietGoi = new Label();
            lblThoiGian = new Label();
            txtThoiGian = new TextBox();
            btnXoa = new Button();
            btnLamMoiForm = new Button();
            pnlGrid = new Panel();
            lblListTitle = new Label();
            chkChiHomNay = new CheckBox();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvDiemDanh = new DataGridView();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
            pnlThongTinThe.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiemDanh).BeginInit();
            SuspendLayout();

            // pnlForm (Khung Quét QR & Nhập mã bên trái)
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnLamMoiForm);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(txtThoiGian);
            pnlForm.Controls.Add(lblThoiGian);
            pnlForm.Controls.Add(pnlThongTinThe);
            pnlForm.Controls.Add(btnCheckIn);
            pnlForm.Controls.Add(txtMaHV);
            pnlForm.Controls.Add(lblNhapMa);
            pnlForm.Controls.Add(picCamera);
            pnlForm.Controls.Add(btnBatCam);
            pnlForm.Controls.Add(cboCamera);
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Dock = DockStyle.Left;
            pnlForm.Location = new Point(0, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(18);
            pnlForm.Size = new Size(340, 620);
            pnlForm.TabIndex = 0;

            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new Point(18, 16);
            lblFormTitle.Text = "Điểm danh hội viên";

            cboCamera.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCamera.Font = new Font("Segoe UI", 9F);
            cboCamera.Location = new Point(18, 50);
            cboCamera.Size = new Size(192, 23);

            btnBatCam.BackColor = Color.FromArgb(37, 99, 235);
            btnBatCam.Cursor = Cursors.Hand;
            btnBatCam.FlatAppearance.BorderSize = 0;
            btnBatCam.FlatStyle = FlatStyle.Flat;
            btnBatCam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBatCam.ForeColor = Color.White;
            btnBatCam.Location = new Point(216, 49);
            btnBatCam.Size = new Size(102, 25);
            btnBatCam.Text = "📷 Bật Cam";
            btnBatCam.UseVisualStyleBackColor = false;
            btnBatCam.Click += btnBatCam_Click;

            picCamera.BackColor = Color.FromArgb(15, 23, 42);
            picCamera.BorderStyle = BorderStyle.FixedSingle;
            picCamera.Location = new Point(18, 82);
            picCamera.Size = new Size(300, 175);
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;

            lblNhapMa.AutoSize = true;
            lblNhapMa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhapMa.ForeColor = Color.FromArgb(71, 85, 105);
            lblNhapMa.Location = new Point(18, 270);
            lblNhapMa.Text = "Nhập Mã hội viên hoặc SĐT *";

            txtMaHV.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtMaHV.Location = new Point(18, 292);
            txtMaHV.PlaceholderText = "Nhập HV001 hoặc quét mã...";
            txtMaHV.Size = new Size(300, 27);
            txtMaHV.KeyDown += txtMaHV_KeyDown;

            btnCheckIn.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(18, 328);
            btnCheckIn.Size = new Size(300, 40);
            btnCheckIn.Text = "✔ ĐIỂM DANH NGAY";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;

            pnlThongTinThe.BackColor = Color.FromArgb(248, 250, 252);
            pnlThongTinThe.BorderStyle = BorderStyle.FixedSingle;
            pnlThongTinThe.Controls.Add(lblChiTietGoi);
            pnlThongTinThe.Controls.Add(lblTrangThaiThe);
            pnlThongTinThe.Controls.Add(lblTenHoiVien);
            pnlThongTinThe.Location = new Point(18, 380);
            pnlThongTinThe.Size = new Size(300, 92);

            lblTenHoiVien.AutoSize = true;
            lblTenHoiVien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTenHoiVien.ForeColor = Color.FromArgb(15, 23, 42);
            lblTenHoiVien.Location = new Point(10, 8);
            lblTenHoiVien.Text = "Hội viên: Chờ quét mã...";

            lblTrangThaiThe.AutoSize = true;
            lblTrangThaiThe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiThe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTrangThaiThe.Location = new Point(10, 30);
            lblTrangThaiThe.Text = "Trạng thái: --";

            lblChiTietGoi.AutoSize = false;
            lblChiTietGoi.Font = new Font("Segoe UI", 8.5F);
            lblChiTietGoi.ForeColor = Color.FromArgb(71, 85, 105);
            lblChiTietGoi.Location = new Point(10, 52);
            lblChiTietGoi.Size = new Size(278, 34);
            lblChiTietGoi.Text = "Gói tập: --";

            lblThoiGian.AutoSize = true;
            lblThoiGian.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblThoiGian.ForeColor = Color.FromArgb(71, 85, 105);
            lblThoiGian.Location = new Point(18, 482);
            lblThoiGian.Text = "Giờ hệ thống";

            txtThoiGian.BackColor = Color.FromArgb(248, 250, 252);
            txtThoiGian.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtThoiGian.ForeColor = Color.FromArgb(37, 99, 235);
            txtThoiGian.Location = new Point(18, 500);
            txtThoiGian.ReadOnly = true;
            txtThoiGian.Size = new Size(300, 24);

            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(18, 536);
            btnXoa.Size = new Size(144, 36);
            btnXoa.Text = "🗑 Xóa lượt";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            btnLamMoiForm.BackColor = Color.FromArgb(241, 245, 249);
            btnLamMoiForm.Cursor = Cursors.Hand;
            btnLamMoiForm.FlatAppearance.BorderSize = 0;
            btnLamMoiForm.FlatStyle = FlatStyle.Flat;
            btnLamMoiForm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoiForm.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoiForm.Location = new Point(174, 536);
            btnLamMoiForm.Size = new Size(144, 36);
            btnLamMoiForm.Text = "↻ Làm mới";
            btnLamMoiForm.UseVisualStyleBackColor = false;
            btnLamMoiForm.Click += btnLamMoiForm_Click;

            // pnlGrid (Lịch sử điểm danh bên phải)
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvDiemDanh);
            pnlGrid.Controls.Add(chkChiHomNay);
            pnlGrid.Controls.Add(btnTimKiem);
            pnlGrid.Controls.Add(txtTimKiem);
            pnlGrid.Controls.Add(lblListTitle);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(358, 0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(18);
            pnlGrid.Size = new Size(642, 620);
            pnlGrid.TabIndex = 1;

            lblListTitle.AutoSize = true;
            lblListTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblListTitle.Location = new Point(18, 18);
            lblListTitle.Text = "Lịch sử điểm danh";

            chkChiHomNay.AutoSize = true;
            chkChiHomNay.Checked = true;
            chkChiHomNay.CheckState = CheckState.Checked;
            chkChiHomNay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkChiHomNay.ForeColor = Color.FromArgb(37, 99, 235);
            chkChiHomNay.Location = new Point(185, 20);
            chkChiHomNay.Text = "Chỉ hôm nay";
            chkChiHomNay.CheckedChanged += chkChiHomNay_CheckedChanged;

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(320, 15);
            txtTimKiem.PlaceholderText = "Tìm mã HV hoặc tên...";
            txtTimKiem.Size = new Size(210, 25);
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(538, 14);
            btnTimKiem.Size = new Size(86, 28);
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;

            dgvDiemDanh.AllowUserToAddRows = false;
            dgvDiemDanh.AllowUserToDeleteRows = false;
            dgvDiemDanh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiemDanh.BackgroundColor = Color.White;
            dgvDiemDanh.BorderStyle = BorderStyle.None;
            dgvDiemDanh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiemDanh.Location = new Point(18, 56);
            dgvDiemDanh.MultiSelect = false;
            dgvDiemDanh.Name = "dgvDiemDanh";
            dgvDiemDanh.ReadOnly = true;
            dgvDiemDanh.RowHeadersVisible = false;
            dgvDiemDanh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiemDanh.Size = new Size(606, 545);
            dgvDiemDanh.CellClick += dgvDiemDanh_CellClick;

            // FrmDiemDanh
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
            Name = "FrmDiemDanh";
            Text = "Điểm danh hội viên";
            Load += FrmDiemDanh_Load;
            Resize += FrmDiemDanh_Resize;
            FormClosing += FrmDiemDanh_FormClosing;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
            pnlThongTinThe.ResumeLayout(false);
            pnlThongTinThe.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiemDanh).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlForm;
        private Label lblFormTitle;
        private ComboBox cboCamera;
        private Button btnBatCam;
        private PictureBox picCamera;
        private Label lblNhapMa;
        private TextBox txtMaHV;
        private Button btnCheckIn;
        private Panel pnlThongTinThe;
        private Label lblTenHoiVien;
        private Label lblTrangThaiThe;
        private Label lblChiTietGoi;
        private Label lblThoiGian;
        private TextBox txtThoiGian;
        private Button btnXoa;
        private Button btnLamMoiForm;
        private Panel pnlGrid;
        private Label lblListTitle;
        private CheckBox chkChiHomNay;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvDiemDanh;
    }
}