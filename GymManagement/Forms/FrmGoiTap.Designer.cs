namespace GymManagement.Forms
{
    partial class FrmGoiTap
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
            lblMaGoi = new Label();
            txtMaGoi = new TextBox();
            lblTenGoi = new Label();
            txtTenGoi = new TextBox();
            lblThoiHan = new Label();
            numThoiHan = new NumericUpDown();
            lblGiaTien = new Label();
            numGiaTien = new NumericUpDown();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoiForm = new Button();
            pnlGrid = new Panel();
            lblListTitle = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvGoiTap = new DataGridView();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiHan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaTien).BeginInit();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGoiTap).BeginInit();
            SuspendLayout();

            // pnlForm (Khung nhập liệu bên trái)
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnLamMoiForm);
            pnlForm.Controls.Add(btnXoa);
            pnlForm.Controls.Add(btnSua);
            pnlForm.Controls.Add(btnThem);
            pnlForm.Controls.Add(txtMoTa);
            pnlForm.Controls.Add(lblMoTa);
            pnlForm.Controls.Add(numGiaTien);
            pnlForm.Controls.Add(lblGiaTien);
            pnlForm.Controls.Add(numThoiHan);
            pnlForm.Controls.Add(lblThoiHan);
            pnlForm.Controls.Add(txtTenGoi);
            pnlForm.Controls.Add(lblTenGoi);
            pnlForm.Controls.Add(txtMaGoi);
            pnlForm.Controls.Add(lblMaGoi);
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
            lblFormTitle.Text = "Thông tin gói tập";

            lblMaGoi.AutoSize = true;
            lblMaGoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaGoi.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaGoi.Location = new Point(18, 56);
            lblMaGoi.Text = "Mã gói tập *";

            txtMaGoi.BackColor = Color.FromArgb(248, 250, 252);
            txtMaGoi.Font = new Font("Segoe UI", 10F);
            txtMaGoi.Location = new Point(18, 78);
            txtMaGoi.ReadOnly = true;
            txtMaGoi.Size = new Size(300, 25);

            lblTenGoi.AutoSize = true;
            lblTenGoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenGoi.ForeColor = Color.FromArgb(71, 85, 105);
            lblTenGoi.Location = new Point(18, 116);
            lblTenGoi.Text = "Tên gói tập *";

            txtTenGoi.Font = new Font("Segoe UI", 10F);
            txtTenGoi.Location = new Point(18, 138);
            txtTenGoi.Size = new Size(300, 25);

            lblThoiHan.AutoSize = true;
            lblThoiHan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThoiHan.ForeColor = Color.FromArgb(71, 85, 105);
            lblThoiHan.Location = new Point(18, 176);
            lblThoiHan.Text = "Thời hạn (Số ngày) *";

            numThoiHan.Font = new Font("Segoe UI", 10F);
            numThoiHan.Location = new Point(18, 198);
            numThoiHan.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            numThoiHan.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThoiHan.Size = new Size(300, 25);
            numThoiHan.Value = new decimal(new int[] { 30, 0, 0, 0 });

            lblGiaTien.AutoSize = true;
            lblGiaTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiaTien.ForeColor = Color.FromArgb(71, 85, 105);
            lblGiaTien.Location = new Point(18, 236);
            lblGiaTien.Text = "Giá tiền (VNĐ) *";

            numGiaTien.Font = new Font("Segoe UI", 10F);
            numGiaTien.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            numGiaTien.Location = new Point(18, 258);
            numGiaTien.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaTien.Size = new Size(300, 25);
            numGiaTien.ThousandsSeparator = true;
            numGiaTien.Value = new decimal(new int[] { 500000, 0, 0, 0 });

            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMoTa.ForeColor = Color.FromArgb(71, 85, 105);
            lblMoTa.Location = new Point(18, 296);
            lblMoTa.Text = "Mô tả quyền lợi";

            txtMoTa.Font = new Font("Segoe UI", 10F);
            txtMoTa.Location = new Point(18, 318);
            txtMoTa.Multiline = true;
            txtMoTa.Size = new Size(300, 68);

            // Các nút thao tác
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(18, 404);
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
            btnSua.Location = new Point(174, 404);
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
            btnXoa.Location = new Point(18, 452);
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
            btnLamMoiForm.Location = new Point(174, 452);
            btnLamMoiForm.Size = new Size(144, 38);
            btnLamMoiForm.Text = "↻ Làm mới";
            btnLamMoiForm.UseVisualStyleBackColor = false;
            btnLamMoiForm.Click += btnLamMoiForm_Click;

            // pnlGrid (Khung danh sách bên phải)
            pnlGrid.BackColor = Color.White;
            pnlGrid.Controls.Add(dgvGoiTap);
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
            lblListTitle.Text = "Danh sách gói tập";

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(310, 15);
            txtTimKiem.PlaceholderText = "Tìm mã hoặc tên gói...";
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

            dgvGoiTap.AllowUserToAddRows = false;
            dgvGoiTap.AllowUserToDeleteRows = false;
            dgvGoiTap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGoiTap.BackgroundColor = Color.White;
            dgvGoiTap.BorderStyle = BorderStyle.None;
            dgvGoiTap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGoiTap.Location = new Point(18, 56);
            dgvGoiTap.MultiSelect = false;
            dgvGoiTap.Name = "dgvGoiTap";
            dgvGoiTap.ReadOnly = true;
            dgvGoiTap.RowHeadersVisible = false;
            dgvGoiTap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGoiTap.Size = new Size(606, 545);
            dgvGoiTap.CellClick += dgvGoiTap_CellClick;

            // FrmGoiTap
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1000, 620);
            Controls.Add(pnlGrid);
            Controls.Add(pnlForm);
            Name = "FrmGoiTap";
            Text = "Quản lý gói tập";
            Load += FrmGoiTap_Load;
            Resize += FrmGoiTap_Resize;
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiHan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaTien).EndInit();
            pnlGrid.ResumeLayout(false);
            pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGoiTap).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblMaGoi;
        private TextBox txtMaGoi;
        private Label lblTenGoi;
        private TextBox txtTenGoi;
        private Label lblThoiHan;
        private NumericUpDown numThoiHan;
        private Label lblGiaTien;
        private NumericUpDown numGiaTien;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoiForm;
        private Panel pnlGrid;
        private Label lblListTitle;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvGoiTap;
    }
}