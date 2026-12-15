namespace GymManagement.Forms
{
    partial class FrmDangKyGoi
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
            lblMaDK = new Label();
            txtMaDK = new TextBox();
            lblHoiVien = new Label();
            cboHoiVien = new ComboBox();
            lblGoiTap = new Label();
            cboGoiTap = new ComboBox();
            lblNgayBatDau = new Label();
            dtpNgayBatDau = new DateTimePicker();
            lblNgayKetThuc = new Label();
            dtpNgayKetThuc = new DateTimePicker();
            lblTongTien = new Label();
            numTongTien = new NumericUpDown();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            btnDangKy = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoiForm = new Button();
            pnlGrid = new Panel();
            lblListTitle = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvDangKy = new DataGridView();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTongTien).BeginInit();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).BeginInit();
            SuspendLayout();

            // pnlForm (Khung lập phiếu bên trái)
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnLamMoiForm);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnCapNhat);
            pnlForm.Controls.Add(btnDangKy);
            pnlForm.Controls.Add(cboTrangThai);
            pnlForm.Controls.Add(lblTrangThai);
            pnlForm.Controls.Add(numTongTien);
            pnlForm.Controls.Add(lblTongTien);
            pnlForm.Controls.Add(dtpNgayKetThuc);
            pnlForm.Controls.Add(lblNgayKetThuc);
            pnlForm.Controls.Add(dtpNgayBatDau);
            pnlForm.Controls.Add(lblNgayBatDau);
            pnlForm.Controls.Add(cboGoiTap);
            pnlForm.Controls.Add(lblGoiTap);
            pnlForm.Controls.Add(cboHoiVien);
            pnlForm.Controls.Add(lblHoiVien);
            pnlForm.Controls.Add(txtMaDK);
            pnlForm.Controls.Add(lblMaDK);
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
            lblFormTitle.Text = "Phiếu đăng ký gói tập";

            lblMaDK.AutoSize = true;
            lblMaDK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaDK.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaDK.Location = new Point(18, 52);
            lblMaDK.Text = "Mã đăng ký";

            txtMaDK.BackColor = Color.FromArgb(248, 250, 252);
            txtMaDK.Font = new Font("Segoe UI", 10F);
            txtMaDK.Location = new Point(18, 73);
            txtMaDK.ReadOnly = true;
            txtMaDK.Size = new Size(300, 25);

            lblHoiVien.AutoSize = true;
            lblHoiVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoiVien.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoiVien.Location = new Point(18, 108);
            lblHoiVien.Text = "Hội viên *";

            cboHoiVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoiVien.Font = new Font("Segoe UI", 10F);
            cboHoiVien.Location = new Point(18, 129);
            cboHoiVien.Size = new Size(300, 25);

            lblGoiTap.AutoSize = true;
            lblGoiTap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGoiTap.ForeColor = Color.FromArgb(71, 85, 105);
            lblGoiTap.Location = new Point(18, 164);
            lblGoiTap.Text = "Gói tập *";

            cboGoiTap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGoiTap.Font = new Font("Segoe UI", 10F);
            cboGoiTap.Location = new Point(18, 185);
            cboGoiTap.Size = new Size(300, 25);
            cboGoiTap.SelectedIndexChanged += cboGoiTap_SelectedIndexChanged;

            lblNgayBatDau.AutoSize = true;
            lblNgayBatDau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayBatDau.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgayBatDau.Location = new Point(18, 220);
            lblNgayBatDau.Text = "Ngày bắt đầu";

            dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";
            dtpNgayBatDau.Font = new Font("Segoe UI", 10F);
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtpNgayBatDau.Location = new Point(18, 241);
            dtpNgayBatDau.Size = new Size(144, 25);
            dtpNgayBatDau.ValueChanged += dtpNgayBatDau_ValueChanged;

            lblNgayKetThuc.AutoSize = true;
            lblNgayKetThuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayKetThuc.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgayKetThuc.Location = new Point(174, 220);
            lblNgayKetThuc.Text = "Ngày hết hạn";

            dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtpNgayKetThuc.Font = new Font("Segoe UI", 10F);
            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.Location = new Point(174, 241);
            dtpNgayKetThuc.Size = new Size(144, 25);

            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(71, 85, 105);
            lblTongTien.Location = new Point(18, 276);
            lblTongTien.Text = "Thành tiền (VNĐ) *";

            numTongTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            numTongTien.ForeColor = Color.FromArgb(22, 163, 74);
            numTongTien.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            numTongTien.Location = new Point(18, 297);
            numTongTien.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numTongTien.Size = new Size(300, 25);
            numTongTien.ThousandsSeparator = true;

            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(71, 85, 105);
            lblTrangThai.Location = new Point(18, 332);
            lblTrangThai.Text = "Trạng thái phiếu";

            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Items.AddRange(new object[] { "Đang hoạt động", "Hết hạn", "Đã hủy" });
            cboTrangThai.Location = new Point(18, 353);
            cboTrangThai.Size = new Size(300, 25);

            // Các nút thao tác
            btnDangKy.BackColor = Color.FromArgb(37, 99, 235);
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatAppearance.BorderSize = 0;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(18, 400);
            btnDangKy.Size = new Size(144, 38);
            btnDangKy.Text = "+ Đăng ký gói";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;

            btnCapNhat.BackColor = Color.FromArgb(245, 158, 11);
            btnCapNhat.Cursor = Cursors.Hand;
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(174, 400);
            btnCapNhat.Size = new Size(144, 38);
            btnCapNhat.Text = "✎ Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;

            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(18, 448);
            btnXoa.Size = new Size(144, 38);
            btnXoa.Text = "🗑 Xóa phiếu";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            btnLamMoiForm.BackColor = Color.FromArgb(241, 245, 249);
            btnLamMoiForm.Cursor = Cursors.Hand;
            btnLamMoiForm.FlatAppearance.BorderSize = 0;
            btnLamMoiForm.FlatStyle = FlatStyle.Flat;
            btnLamMoiForm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiForm.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoiForm.Location = new Point(174, 448);
            btnLamMoiForm.Size = new Size(144, 38);
            btnLamMoiForm.Text = "↻ Làm mới";
            btnLamMoiForm.UseVisualStyleBackColor = false;
            btnLamMoiForm.Click += btnLamMoiForm_Click;

            // pnlGrid (Khung danh sách bên phải)
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvDangKy);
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
            lblListTitle.Text = "Lịch sử đăng ký gói tập";

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(310, 15);
            txtTimKiem.PlaceholderText = "Tìm mã HV, tên HV hoặc gói...";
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

            dgvDangKy.AllowUserToAddRows = false;
            dgvDangKy.AllowUserToDeleteRows = false;
            dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDangKy.BackgroundColor = Color.White;
            dgvDangKy.BorderStyle = BorderStyle.None;
            dgvDangKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDangKy.Location = new Point(18, 56);
            dgvDangKy.MultiSelect = false;
            dgvDangKy.Name = "dgvDangKy";
            dgvDangKy.ReadOnly = true;
            dgvDangKy.RowHeadersVisible = false;
            dgvDangKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDangKy.Size = new Size(606, 545);
            dgvDangKy.CellClick += dgvDangKy_CellClick;

            // FrmDangKyGoi
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
            Name = "FrmDangKyGoi";
            Text = "Đăng ký gói tập";
            Load += FrmDangKyGoi_Load;
            Resize += FrmDangKyGoi_Resize;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTongTien).EndInit();
            pnlGrid.ResumeLayout(false);
            pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblMaDK;
        private TextBox txtMaDK;
        private Label lblHoiVien;
        private ComboBox cboHoiVien;
        private Label lblGoiTap;
        private ComboBox cboGoiTap;
        private Label lblNgayBatDau;
        private DateTimePicker dtpNgayBatDau;
        private Label lblNgayKetThuc;
        private DateTimePicker dtpNgayKetThuc;
        private Label lblTongTien;
        private NumericUpDown numTongTien;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Button btnDangKy;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoiForm;
        private Panel pnlGrid;
        private Label lblListTitle;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvDangKy;
    }
}