namespace GymManagement.Forms
{
    partial class FrmHoiVien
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
            lblMaHV = new Label();
            txtMaHV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblLoaiNguoi = new Label();
            cboLoaiNguoi = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoiForm = new Button();
            pnlGrid = new Panel();
            lblListTitle = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvHoiVien = new DataGridView();
            pnlForm.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoiVien).BeginInit();
            SuspendLayout();

            // pnlForm
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnLamMoiForm);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnSua);
            pnlForm.Controls.Add(btnThem);
            pnlForm.Controls.Add(cboLoaiNguoi);
            pnlForm.Controls.Add(lblLoaiNguoi);
            pnlForm.Controls.Add(txtSDT);
            pnlForm.Controls.Add(lblSDT);
            pnlForm.Controls.Add(dtpNgaySinh);
            pnlForm.Controls.Add(lblNgaySinh);
            pnlForm.Controls.Add(cboGioiTinh);
            pnlForm.Controls.Add(lblGioiTinh);
            pnlForm.Controls.Add(txtHoTen);
            pnlForm.Controls.Add(lblHoTen);
            pnlForm.Controls.Add(txtMaHV);
            pnlForm.Controls.Add(lblMaHV);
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
            lblFormTitle.Text = "Thông tin hội viên";

            lblMaHV.AutoSize = true;
            lblMaHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaHV.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaHV.Location = new Point(18, 56);
            lblMaHV.Text = "Mã hội viên *";

            txtMaHV.BackColor = Color.FromArgb(248, 250, 252);
            txtMaHV.Font = new Font("Segoe UI", 10F);
            txtMaHV.Location = new Point(18, 78);
            txtMaHV.ReadOnly = true;
            txtMaHV.Size = new Size(300, 25);

            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoTen.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoTen.Location = new Point(18, 116);
            lblHoTen.Text = "Họ và tên *";

            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Location = new Point(18, 138);
            txtHoTen.Size = new Size(300, 25);

            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGioiTinh.ForeColor = Color.FromArgb(71, 85, 105);
            lblGioiTinh.Location = new Point(18, 176);
            lblGioiTinh.Text = "Giới tính";

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Font = new Font("Segoe UI", 10F);
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cboGioiTinh.Location = new Point(18, 198);
            cboGioiTinh.Size = new Size(135, 25);

            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgaySinh.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgaySinh.Location = new Point(165, 176);
            lblNgaySinh.Text = "Ngày sinh";

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 10F);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(165, 198);
            dtpNgaySinh.Size = new Size(153, 25);

            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSDT.ForeColor = Color.FromArgb(71, 85, 105);
            lblSDT.Location = new Point(18, 236);
            lblSDT.Text = "Số điện thoại *";

            txtSDT.Font = new Font("Segoe UI", 10F);
            txtSDT.Location = new Point(18, 258);
            txtSDT.Size = new Size(300, 25);

            lblLoaiNguoi.AutoSize = true;
            lblLoaiNguoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoaiNguoi.ForeColor = Color.FromArgb(71, 85, 105);
            lblLoaiNguoi.Location = new Point(18, 296);
            lblLoaiNguoi.Text = "Loại người";

            cboLoaiNguoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiNguoi.Font = new Font("Segoe UI", 10F);
            cboLoaiNguoi.Items.AddRange(new object[] { "HoiVien", "KhachVangLai" });
            cboLoaiNguoi.Location = new Point(18, 318);
            cboLoaiNguoi.Size = new Size(300, 25);

            // Các nút thao tác
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 368);
            btnThem.Size = new Size(144, 38);
            btnThem.Text = "+ Thêm mới";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            btnSua.BackColor = Color.FromArgb(245, 158, 11);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(174, 368);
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
            btnXoa.Location = new Point(18, 416);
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
            btnLamMoiForm.Location = new Point(174, 416);
            btnLamMoiForm.Size = new Size(144, 38);
            btnLamMoiForm.Text = "↻ Làm mới";
            btnLamMoiForm.UseVisualStyleBackColor = false;
            btnLamMoiForm.Click += btnLamMoiForm_Click;

            // pnlGrid
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvHoiVien);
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
            lblListTitle.Text = "Danh sách hội viên";

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(310, 15);
            txtTimKiem.PlaceholderText = "Tìm mã, họ tên hoặc SĐT...";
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

            dgvHoiVien.AllowUserToAddRows = false;
            dgvHoiVien.AllowUserToDeleteRows = false;
            dgvHoiVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoiVien.BackgroundColor = Color.White;
            dgvHoiVien.BorderStyle = BorderStyle.None;
            dgvHoiVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoiVien.Location = new Point(18, 56);
            dgvHoiVien.MultiSelect = false;
            dgvHoiVien.Name = "dgvHoiVien";
            dgvHoiVien.ReadOnly = true;
            dgvHoiVien.RowHeadersVisible = false;
            dgvHoiVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoiVien.Size = new Size(606, 545);
            dgvHoiVien.CellClick += dgvHoiVien_CellClick;

            // FrmHoiVien
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
            Padding = new Padding(0);
            Name = "FrmHoiVien";
            Text = "Quản lý hội viên";
            Load += FrmHoiVien_Load;
            Resize += FrmHoiVien_Resize;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoiVien).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblMaHV;
        private TextBox txtMaHV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblLoaiNguoi;
        private ComboBox cboLoaiNguoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoiForm;
        private Panel pnlGrid;
        private Label lblListTitle;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvHoiVien;
    }
}