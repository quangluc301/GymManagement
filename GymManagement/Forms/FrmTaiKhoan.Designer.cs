namespace GymManagement.Forms
{
    partial class FrmTaiKhoan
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
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            chkTrangThai = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoiForm = new Button();
            pnlGrid = new Panel();
            lblListTitle = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvTaiKhoan = new DataGridView();
            pnlForm.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();

            // pnlForm (Khung nhập liệu bên trái)
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnLamMoiForm);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnSua);
            pnlForm.Controls.Add(btnThem);
            pnlForm.Controls.Add(chkTrangThai);
            pnlForm.Controls.Add(cboVaiTro);
            pnlForm.Controls.Add(lblVaiTro);
            pnlForm.Controls.Add(txtHoTen);
            pnlForm.Controls.Add(lblHoTen);
            pnlForm.Controls.Add(txtMatKhau);
            pnlForm.Controls.Add(lblMatKhau);
            pnlForm.Controls.Add(txtTenDangNhap);
            pnlForm.Controls.Add(lblTenDangNhap);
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
            lblFormTitle.Text = "Thông tin tài khoản";

            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenDangNhap.ForeColor = Color.FromArgb(71, 85, 105);
            lblTenDangNhap.Location = new Point(18, 56);
            lblTenDangNhap.Text = "Tên đăng nhập *";

            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Location = new Point(18, 78);
            txtTenDangNhap.Size = new Size(300, 25);

            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
            lblMatKhau.Location = new Point(18, 116);
            lblMatKhau.Text = "Mật khẩu *";

            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(18, 138);
            txtMatKhau.PlaceholderText = "Nhập mật khẩu...";
            txtMatKhau.Size = new Size(300, 25);
            txtMatKhau.UseSystemPasswordChar = true;

            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoTen.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoTen.Location = new Point(18, 176);
            lblHoTen.Text = "Họ và tên nhân viên *";

            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Location = new Point(18, 198);
            txtHoTen.Size = new Size(300, 25);

            lblVaiTro.AutoSize = true;
            lblVaiTro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVaiTro.ForeColor = Color.FromArgb(71, 85, 105);
            lblVaiTro.Location = new Point(18, 236);
            lblVaiTro.Text = "Vai trò hệ thống";

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Font = new Font("Segoe UI", 10F);
            cboVaiTro.Items.AddRange(new object[] { "NhanVien", "Admin" });
            cboVaiTro.Location = new Point(18, 258);
            cboVaiTro.Size = new Size(300, 25);

            chkTrangThai.AutoSize = true;
            chkTrangThai.Checked = true;
            chkTrangThai.CheckState = CheckState.Checked;
            chkTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            chkTrangThai.Location = new Point(18, 298);
            chkTrangThai.Text = "Đang hoạt động (Cho phép đăng nhập)";

            // Các nút thao tác
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 344);
            btnThem.Size = new Size(144, 38);
            btnThem.Text = "+ Tạo tài khoản";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            btnSua.BackColor = Color.FromArgb(245, 158, 11);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(174, 344);
            btnSua.Size = new Size(144, 38);
            btnSua.Text = "✎ Cập nhật";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;

            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(18, 392);
            btnXoa.Size = new Size(144, 38);
            btnXoa.Text = "🗑 Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            btnLamMoiForm.BackColor = Color.FromArgb(241, 245, 249);
            btnLamMoiForm.Cursor = Cursors.Hand;
            btnLamMoiForm.FlatAppearance.BorderSize = 0;
            btnLamMoiForm.FlatStyle = FlatStyle.Flat;
            btnLamMoiForm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiForm.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoiForm.Location = new Point(174, 392);
            btnLamMoiForm.Size = new Size(144, 38);
            btnLamMoiForm.Text = "↻ Làm mới";
            btnLamMoiForm.UseVisualStyleBackColor = false;
            btnLamMoiForm.Click += btnLamMoiForm_Click;

            // pnlGrid (Khung danh sách bên phải)
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvTaiKhoan);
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
            lblListTitle.Text = "Danh sách tài khoản hệ thống";

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(310, 15);
            txtTimKiem.PlaceholderText = "Tìm tên đăng nhập hoặc họ tên...";
            txtTimKiem.Size = new Size(220, 25);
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

            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.BackgroundColor = Color.White;
            dgvTaiKhoan.BorderStyle = BorderStyle.None;
            dgvTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaiKhoan.Location = new Point(18, 56);
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersVisible = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(606, 545);
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;

            // FrmTaiKhoan
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
            Name = "FrmTaiKhoan";
            Text = "Quản lý tài khoản";
            Load += FrmTaiKhoan_Load;
            Resize += FrmTaiKhoan_Resize;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private CheckBox chkTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoiForm;
        private Panel pnlGrid;
        private Label lblListTitle;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvTaiKhoan;
    }
}