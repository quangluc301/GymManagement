namespace GymManagement.Forms
{
    partial class TrangChu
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
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            btnDangXuat = new Button();
            btnMenuTaiKhoan = new Button();
            btnMenuDiemDanh = new Button();
            btnMenuDangKyGoi = new Button();
            btnMenuGoiTap = new Button();
            btnMenuHoiVien = new Button();
            btnMenuTongQuan = new Button();
            pnlLogo = new Panel();
            lblLogoTitle = new Label();
            pnlTopBar = new Panel();
            lblNguoiDung = new Label();
            lblThoiGian = new Label();
            lblPageTitle = new Label();
            pnlMainContent = new Panel();
            pnlDashboard = new Panel();
            pnlRecentBox = new Panel();
            dgvGanDay = new DataGridView();
            btnLamMoi = new Button();
            lblRecentTitle = new Label();
            pnlCards = new TableLayoutPanel();
            cardHoiVien = new Panel();
            lblCardHVSub = new Label();
            lblCardHVValue = new Label();
            lblCardHVTitle = new Label();
            cardGoiTap = new Panel();
            lblCardGTSub = new Label();
            lblCardGTValue = new Label();
            lblCardGTTitle = new Label();
            cardCheckIn = new Panel();
            lblCardCISub = new Label();
            lblCardCIValue = new Label();
            lblCardCITitle = new Label();
            cardDoanhThu = new Panel();
            lblCardDTSub = new Label();
            lblCardDTValue = new Label();
            lblCardDTTitle = new Label();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlMainContent.SuspendLayout();
            pnlDashboard.SuspendLayout();
            pnlRecentBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGanDay).BeginInit();
            pnlCards.SuspendLayout();
            cardHoiVien.SuspendLayout();
            cardGoiTap.SuspendLayout();
            cardCheckIn.SuspendLayout();
            cardDoanhThu.SuspendLayout();
            SuspendLayout();
            
            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnMenuTaiKhoan);
            pnlSidebar.Controls.Add(btnMenuDiemDanh);
            pnlSidebar.Controls.Add(btnMenuDangKyGoi);
            pnlSidebar.Controls.Add(btnMenuGoiTap);
            pnlSidebar.Controls.Add(btnMenuHoiVien);
            pnlSidebar.Controls.Add(btnMenuTongQuan);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(274, 907);
            pnlSidebar.TabIndex = 0;

            // btnDangXuat
            btnDangXuat.BackColor = Color.FromArgb(30, 41, 59);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.FromArgb(248, 250, 252);
            btnDangXuat.Location = new Point(0, 843);
            btnDangXuat.Margin = new Padding(3, 4, 3, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(25, 0, 0, 0);
            btnDangXuat.Size = new Size(274, 64);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "🚪   Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;

            // btnMenuTaiKhoan
            btnMenuTaiKhoan.BackColor = Color.FromArgb(15, 23, 42);
            btnMenuTaiKhoan.Cursor = Cursors.Hand;
            btnMenuTaiKhoan.Dock = DockStyle.Top;
            btnMenuTaiKhoan.FlatAppearance.BorderSize = 0;
            btnMenuTaiKhoan.FlatStyle = FlatStyle.Flat;
            btnMenuTaiKhoan.Font = new Font("Segoe UI", 10.5F);
            btnMenuTaiKhoan.ForeColor = Color.FromArgb(203, 213, 225);
            btnMenuTaiKhoan.Location = new Point(0, 447);
            btnMenuTaiKhoan.Margin = new Padding(3, 4, 3, 4);
            btnMenuTaiKhoan.Name = "btnMenuTaiKhoan";
            btnMenuTaiKhoan.Padding = new Padding(25, 0, 0, 0);
            btnMenuTaiKhoan.Size = new Size(274, 64);
            btnMenuTaiKhoan.TabIndex = 6;
            btnMenuTaiKhoan.Text = "🔐   Quản lý tài khoản";
            btnMenuTaiKhoan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuTaiKhoan.UseVisualStyleBackColor = false;
            btnMenuTaiKhoan.Click += MenuButton_Click;
            
            // btnMenuDiemDanh
            btnMenuDiemDanh.BackColor = Color.FromArgb(15, 23, 42);
            btnMenuDiemDanh.Cursor = Cursors.Hand;
            btnMenuDiemDanh.Dock = DockStyle.Top;
            btnMenuDiemDanh.FlatAppearance.BorderSize = 0;
            btnMenuDiemDanh.FlatStyle = FlatStyle.Flat;
            btnMenuDiemDanh.Font = new Font("Segoe UI", 10.5F);
            btnMenuDiemDanh.ForeColor = Color.FromArgb(203, 213, 225);
            btnMenuDiemDanh.Location = new Point(0, 383);
            btnMenuDiemDanh.Margin = new Padding(3, 4, 3, 4);
            btnMenuDiemDanh.Name = "btnMenuDiemDanh";
            btnMenuDiemDanh.Padding = new Padding(25, 0, 0, 0);
            btnMenuDiemDanh.Size = new Size(274, 64);
            btnMenuDiemDanh.TabIndex = 5;
            btnMenuDiemDanh.Text = "✅   Điểm danh";
            btnMenuDiemDanh.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDiemDanh.UseVisualStyleBackColor = false;
            btnMenuDiemDanh.Click += MenuButton_Click;
            
            // btnMenuDangKyGoi 
            btnMenuDangKyGoi.BackColor = Color.FromArgb(15, 23, 42);
            btnMenuDangKyGoi.Cursor = Cursors.Hand;
            btnMenuDangKyGoi.Dock = DockStyle.Top;
            btnMenuDangKyGoi.FlatAppearance.BorderSize = 0;
            btnMenuDangKyGoi.FlatStyle = FlatStyle.Flat;
            btnMenuDangKyGoi.Font = new Font("Segoe UI", 10.5F);
            btnMenuDangKyGoi.ForeColor = Color.FromArgb(203, 213, 225);
            btnMenuDangKyGoi.Location = new Point(0, 319);
            btnMenuDangKyGoi.Margin = new Padding(3, 4, 3, 4);
            btnMenuDangKyGoi.Name = "btnMenuDangKyGoi";
            btnMenuDangKyGoi.Padding = new Padding(25, 0, 0, 0);
            btnMenuDangKyGoi.Size = new Size(274, 64);
            btnMenuDangKyGoi.TabIndex = 4;
            btnMenuDangKyGoi.Text = "💳  Đăng ký gói tập";
            btnMenuDangKyGoi.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDangKyGoi.UseVisualStyleBackColor = false;
            btnMenuDangKyGoi.Click += MenuButton_Click;
             
            // btnMenuGoiTap
            btnMenuGoiTap.BackColor = Color.FromArgb(15, 23, 42);
            btnMenuGoiTap.Cursor = Cursors.Hand;
            btnMenuGoiTap.Dock = DockStyle.Top;
            btnMenuGoiTap.FlatAppearance.BorderSize = 0;
            btnMenuGoiTap.FlatStyle = FlatStyle.Flat;
            btnMenuGoiTap.Font = new Font("Segoe UI", 10.5F);
            btnMenuGoiTap.ForeColor = Color.FromArgb(203, 213, 225);
            btnMenuGoiTap.Location = new Point(0, 255);
            btnMenuGoiTap.Margin = new Padding(3, 4, 3, 4);
            btnMenuGoiTap.Name = "btnMenuGoiTap";
            btnMenuGoiTap.Padding = new Padding(25, 0, 0, 0);
            btnMenuGoiTap.Size = new Size(274, 64);
            btnMenuGoiTap.TabIndex = 3;
            btnMenuGoiTap.Text = "🏋️   Gói tập";
            btnMenuGoiTap.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuGoiTap.UseVisualStyleBackColor = false;
            btnMenuGoiTap.Click += MenuButton_Click;
            
            // btnMenuHoiVien
            btnMenuHoiVien.BackColor = Color.FromArgb(15, 23, 42);
            btnMenuHoiVien.Cursor = Cursors.Hand;
            btnMenuHoiVien.Dock = DockStyle.Top;
            btnMenuHoiVien.FlatAppearance.BorderSize = 0;
            btnMenuHoiVien.FlatStyle = FlatStyle.Flat;
            btnMenuHoiVien.Font = new Font("Segoe UI", 10.5F);
            btnMenuHoiVien.ForeColor = Color.FromArgb(203, 213, 225);
            btnMenuHoiVien.Location = new Point(0, 191);
            btnMenuHoiVien.Margin = new Padding(3, 4, 3, 4);
            btnMenuHoiVien.Name = "btnMenuHoiVien";
            btnMenuHoiVien.Padding = new Padding(25, 0, 0, 0);
            btnMenuHoiVien.Size = new Size(274, 64);
            btnMenuHoiVien.TabIndex = 2;
            btnMenuHoiVien.Text = "👥   Hội viên";
            btnMenuHoiVien.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuHoiVien.UseVisualStyleBackColor = false;
            btnMenuHoiVien.Click += MenuButton_Click;
             
            // btnMenuTongQuan
            btnMenuTongQuan.BackColor = Color.FromArgb(37, 99, 235);
            btnMenuTongQuan.Cursor = Cursors.Hand;
            btnMenuTongQuan.Dock = DockStyle.Top;
            btnMenuTongQuan.FlatAppearance.BorderSize = 0;
            btnMenuTongQuan.FlatStyle = FlatStyle.Flat;
            btnMenuTongQuan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnMenuTongQuan.ForeColor = Color.White;
            btnMenuTongQuan.Location = new Point(0, 127);
            btnMenuTongQuan.Margin = new Padding(3, 4, 3, 4);
            btnMenuTongQuan.Name = "btnMenuTongQuan";
            btnMenuTongQuan.Padding = new Padding(25, 0, 0, 0);
            btnMenuTongQuan.Size = new Size(274, 64);
            btnMenuTongQuan.TabIndex = 1;
            btnMenuTongQuan.Text = "📊   Thống kê";
            btnMenuTongQuan.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuTongQuan.UseVisualStyleBackColor = false;
            btnMenuTongQuan.Click += MenuButton_Click;
            
            // pnlLogo
            pnlLogo.BackColor = Color.FromArgb(10, 16, 30);
            pnlLogo.Controls.Add(lblLogoTitle);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Margin = new Padding(3, 4, 3, 4);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(274, 127);
            pnlLogo.TabIndex = 0;
             
            // lblLogoTitle
            lblLogoTitle.AutoSize = true;
            lblLogoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogoTitle.ForeColor = Color.White;
            lblLogoTitle.Location = new Point(12, 47);
            lblLogoTitle.Name = "lblLogoTitle";
            lblLogoTitle.Size = new Size(250, 30);
            lblLogoTitle.TabIndex = 1;
            lblLogoTitle.Text = "QUẢN LÝ PHÒNG GYM";
             
            // pnlTopBar
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(lblNguoiDung);
            pnlTopBar.Controls.Add(lblThoiGian);
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(274, 0);
            pnlTopBar.Margin = new Padding(3, 4, 3, 4);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1075, 85);
            pnlTopBar.TabIndex = 1;
             
            // lblNguoiDung
            lblNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNguoiDung.ForeColor = Color.FromArgb(37, 99, 235);
            lblNguoiDung.Location = new Point(795, 17);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(263, 23);
            lblNguoiDung.TabIndex = 1;
            lblNguoiDung.Text = "Xin chào, Quản trị viên (Admin)";
            lblNguoiDung.TextAlign = ContentAlignment.MiddleRight;

            // lblThoiGian
            lblThoiGian.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblThoiGian.AutoSize = true;
            lblThoiGian.Font = new Font("Segoe UI", 8.5F);
            lblThoiGian.ForeColor = Color.FromArgb(100, 116, 139);
            lblThoiGian.Location = new Point(887, 47);
            lblThoiGian.Name = "lblThoiGian";
            lblThoiGian.Size = new Size(143, 20);
            lblThoiGian.TabIndex = 2;
            lblThoiGian.Text = "09/12/2026 00:00:00";
             
            // lblPageTitle
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(27, 24);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(138, 32);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Tổng quan";
             
            // pnlMainContent
            pnlMainContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlMainContent.Controls.Add(pnlDashboard);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(274, 85);
            pnlMainContent.Margin = new Padding(3, 4, 3, 4);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Padding = new Padding(27, 32, 27, 32);
            pnlMainContent.Size = new Size(1075, 822);
            pnlMainContent.TabIndex = 2;
             
            // pnlDashboard
            pnlDashboard.Controls.Add(pnlRecentBox);
            pnlDashboard.Controls.Add(pnlCards);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(27, 32);
            pnlDashboard.Margin = new Padding(3, 4, 3, 4);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(1021, 758);
            pnlDashboard.TabIndex = 0;
             
            // pnlRecentBox
            pnlRecentBox.BackColor = Color.White;
            pnlRecentBox.Controls.Add(dgvGanDay);
            pnlRecentBox.Controls.Add(btnLamMoi);
            pnlRecentBox.Controls.Add(lblRecentTitle);
            pnlRecentBox.Dock = DockStyle.Fill;
            pnlRecentBox.Location = new Point(0, 167);
            pnlRecentBox.Margin = new Padding(3, 4, 3, 4);
            pnlRecentBox.Name = "pnlRecentBox";
            pnlRecentBox.Padding = new Padding(21, 24, 21, 24);
            pnlRecentBox.Size = new Size(1021, 591);
            pnlRecentBox.TabIndex = 1;
             
            // dgvGanDay
            dgvGanDay.AllowUserToAddRows = false;
            dgvGanDay.AllowUserToDeleteRows = false;
            dgvGanDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGanDay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGanDay.BackgroundColor = Color.White;
            dgvGanDay.BorderStyle = BorderStyle.None;
            dgvGanDay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGanDay.Location = new Point(21, 75);
            dgvGanDay.Margin = new Padding(3, 4, 3, 4);
            dgvGanDay.Name = "dgvGanDay";
            dgvGanDay.ReadOnly = true;
            dgvGanDay.RowHeadersVisible = false;
            dgvGanDay.RowHeadersWidth = 51;
            dgvGanDay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGanDay.Size = new Size(980, 491);
            dgvGanDay.TabIndex = 2;
             
            // btnLamMoi
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.FromArgb(241, 245, 249);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoi.Location = new Point(887, 19);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(114, 40);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "↻ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            
            // lblRecentTitle
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecentTitle.Location = new Point(21, 24);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(267, 28);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "Lịch sử điểm danh gần đây";
           
            // pnlCards
            pnlCards.ColumnCount = 4;
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.Controls.Add(cardHoiVien, 0, 0);
            pnlCards.Controls.Add(cardGoiTap, 1, 0);
            pnlCards.Controls.Add(cardCheckIn, 2, 0);
            pnlCards.Controls.Add(cardDoanhThu, 3, 0);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(0, 0);
            pnlCards.Margin = new Padding(3, 4, 3, 4);
            pnlCards.Name = "pnlCards";
            pnlCards.RowCount = 1;
            pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlCards.Size = new Size(1021, 167);
            pnlCards.TabIndex = 0;
             
            // cardHoiVien
            cardHoiVien.BackColor = Color.White;
            cardHoiVien.Controls.Add(lblCardHVSub);
            cardHoiVien.Controls.Add(lblCardHVValue);
            cardHoiVien.Controls.Add(lblCardHVTitle);
            cardHoiVien.Dock = DockStyle.Fill;
            cardHoiVien.Location = new Point(0, 0);
            cardHoiVien.Margin = new Padding(0, 0, 14, 0);
            cardHoiVien.Name = "cardHoiVien";
            cardHoiVien.Padding = new Padding(18, 21, 18, 21);
            cardHoiVien.Size = new Size(241, 167);
            cardHoiVien.TabIndex = 0;

            // lblCardHVSub
            lblCardHVSub.AutoSize = true;
            lblCardHVSub.Font = new Font("Segoe UI", 8.5F);
            lblCardHVSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardHVSub.Location = new Point(18, 117);
            lblCardHVSub.Name = "lblCardHVSub";
            lblCardHVSub.Size = new Size(167, 20);
            lblCardHVSub.TabIndex = 0;
            lblCardHVSub.Text = "Hội viên trong hệ thống";
             
            // lblCardHVValue
            lblCardHVValue.AutoSize = true;
            lblCardHVValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardHVValue.ForeColor = Color.FromArgb(37, 99, 235);
            lblCardHVValue.Location = new Point(16, 53);
            lblCardHVValue.Name = "lblCardHVValue";
            lblCardHVValue.Size = new Size(64, 50);
            lblCardHVValue.TabIndex = 1;
            lblCardHVValue.Text = "10";
             
            // lblCardHVTitle
            lblCardHVTitle.AutoSize = true;
            lblCardHVTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardHVTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardHVTitle.Location = new Point(18, 21);
            lblCardHVTitle.Name = "lblCardHVTitle";
            lblCardHVTitle.Size = new Size(122, 20);
            lblCardHVTitle.TabIndex = 2;
            lblCardHVTitle.Text = "TỔNG HỘI VIÊN";
             
            // cardGoiTap
            cardGoiTap.BackColor = Color.White;
            cardGoiTap.Controls.Add(lblCardGTSub);
            cardGoiTap.Controls.Add(lblCardGTValue);
            cardGoiTap.Controls.Add(lblCardGTTitle);
            cardGoiTap.Dock = DockStyle.Fill;
            cardGoiTap.Location = new Point(262, 0);
            cardGoiTap.Margin = new Padding(7, 0, 7, 0);
            cardGoiTap.Name = "cardGoiTap";
            cardGoiTap.Padding = new Padding(18, 21, 18, 21);
            cardGoiTap.Size = new Size(241, 167);
            cardGoiTap.TabIndex = 1;
             
            // lblCardGTSub
            lblCardGTSub.AutoSize = true;
            lblCardGTSub.Font = new Font("Segoe UI", 8.5F);
            lblCardGTSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardGTSub.Location = new Point(18, 117);
            lblCardGTSub.Name = "lblCardGTSub";
            lblCardGTSub.Size = new Size(153, 20);
            lblCardGTSub.TabIndex = 0;
            lblCardGTSub.Text = "Thẻ tập đang hiệu lực";
             
            // lblCardGTValue
            lblCardGTValue.AutoSize = true;
            lblCardGTValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardGTValue.ForeColor = Color.FromArgb(16, 185, 129);
            lblCardGTValue.Location = new Point(16, 53);
            lblCardGTValue.Name = "lblCardGTValue";
            lblCardGTValue.Size = new Size(43, 50);
            lblCardGTValue.TabIndex = 1;
            lblCardGTValue.Text = "0";
             
            // lblCardGTTitle
            lblCardGTTitle.AutoSize = true;
            lblCardGTTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardGTTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardGTTitle.Location = new Point(18, 21);
            lblCardGTTitle.Name = "lblCardGTTitle";
            lblCardGTTitle.Size = new Size(159, 20);
            lblCardGTTitle.TabIndex = 2;
            lblCardGTTitle.Text = "GÓI ĐANG CÒN HẠN";
             
            // cardCheckIn
            cardCheckIn.BackColor = Color.White;
            cardCheckIn.Controls.Add(lblCardCISub);
            cardCheckIn.Controls.Add(lblCardCIValue);
            cardCheckIn.Controls.Add(lblCardCITitle);
            cardCheckIn.Dock = DockStyle.Fill;
            cardCheckIn.Location = new Point(517, 0);
            cardCheckIn.Margin = new Padding(7, 0, 7, 0);
            cardCheckIn.Name = "cardCheckIn";
            cardCheckIn.Padding = new Padding(18, 21, 18, 21);
            cardCheckIn.Size = new Size(241, 167);
            cardCheckIn.TabIndex = 2;
             
            // lblCardCISub
            lblCardCISub.AutoSize = true;
            lblCardCISub.Font = new Font("Segoe UI", 8.5F);
            lblCardCISub.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardCISub.Location = new Point(18, 117);
            lblCardCISub.Name = "lblCardCISub";
            lblCardCISub.Size = new Size(160, 20);
            lblCardCISub.TabIndex = 0;
            lblCardCISub.Text = "Lượt điểm danh hợp lệ";
             
            // lblCardCIValue
            lblCardCIValue.AutoSize = true;
            lblCardCIValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblCardCIValue.ForeColor = Color.FromArgb(245, 158, 11);
            lblCardCIValue.Location = new Point(16, 53);
            lblCardCIValue.Name = "lblCardCIValue";
            lblCardCIValue.Size = new Size(43, 50);
            lblCardCIValue.TabIndex = 1;
            lblCardCIValue.Text = "0";
             
            // lblCardCITitle
            lblCardCITitle.AutoSize = true;
            lblCardCITitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardCITitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardCITitle.Location = new Point(18, 21);
            lblCardCITitle.Name = "lblCardCITitle";
            lblCardCITitle.Size = new Size(154, 20);
            lblCardCITitle.TabIndex = 2;
            lblCardCITitle.Text = "CHECK-IN HÔM NAY";
             
            // cardDoanhThu
            cardDoanhThu.BackColor = Color.White;
            cardDoanhThu.Controls.Add(lblCardDTSub);
            cardDoanhThu.Controls.Add(lblCardDTValue);
            cardDoanhThu.Controls.Add(lblCardDTTitle);
            cardDoanhThu.Dock = DockStyle.Fill;
            cardDoanhThu.Location = new Point(779, 0);
            cardDoanhThu.Margin = new Padding(14, 0, 0, 0);
            cardDoanhThu.Name = "cardDoanhThu";
            cardDoanhThu.Padding = new Padding(18, 21, 18, 21);
            cardDoanhThu.Size = new Size(242, 167);
            cardDoanhThu.TabIndex = 3;
            
            // lblCardDTSub
            lblCardDTSub.AutoSize = true;
            lblCardDTSub.Font = new Font("Segoe UI", 8.5F);
            lblCardDTSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardDTSub.Location = new Point(18, 117);
            lblCardDTSub.Name = "lblCardDTSub";
            lblCardDTSub.Size = new Size(134, 20);
            lblCardDTSub.TabIndex = 0;
            lblCardDTSub.Text = "Từ đăng ký gói tập";
             
            // lblCardDTValue
            lblCardDTValue.AutoSize = true;
            lblCardDTValue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblCardDTValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardDTValue.Location = new Point(16, 59);
            lblCardDTValue.Name = "lblCardDTValue";
            lblCardDTValue.Size = new Size(60, 40);
            lblCardDTValue.TabIndex = 1;
            lblCardDTValue.Text = "0 đ";
             
            // lblCardDTTitle
            lblCardDTTitle.AutoSize = true;
            lblCardDTTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardDTTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCardDTTitle.Location = new Point(18, 21);
            lblCardDTTitle.Name = "lblCardDTTitle";
            lblCardDTTitle.Size = new Size(147, 20);
            lblCardDTTitle.TabIndex = 2;
            lblCardDTTitle.Text = "TỔNG DOANH THU";
             
            // timerClock
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
             
            // TrangChu
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 907);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 784);
            Name = "TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Phòng Gym - Trang chủ";
            Load += TrangChu_Load;
            pnlSidebar.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlMainContent.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlRecentBox.ResumeLayout(false);
            pnlRecentBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGanDay).EndInit();
            pnlCards.ResumeLayout(false);
            cardHoiVien.ResumeLayout(false);
            cardHoiVien.PerformLayout();
            cardGoiTap.ResumeLayout(false);
            cardGoiTap.PerformLayout();
            cardCheckIn.ResumeLayout(false);
            cardCheckIn.PerformLayout();
            cardDoanhThu.ResumeLayout(false);
            cardDoanhThu.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlSidebar;
        private Panel pnlLogo;
        private Label lblLogoTitle;
        private Button btnMenuTongQuan;
        private Button btnMenuHoiVien;
        private Button btnMenuGoiTap;
        private Button btnMenuDangKyGoi;
        private Button btnMenuDiemDanh;
        private Button btnMenuTaiKhoan;
        private Button btnDangXuat;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Label lblNguoiDung;
        private Label lblThoiGian;
        private Panel pnlMainContent;
        private Panel pnlDashboard;
        private TableLayoutPanel pnlCards;
        private Panel cardHoiVien;
        private Label lblCardHVTitle;
        private Label lblCardHVValue;
        private Label lblCardHVSub;
        private Panel cardGoiTap;
        private Label lblCardGTTitle;
        private Label lblCardGTValue;
        private Label lblCardGTSub;
        private Panel cardCheckIn;
        private Label lblCardCITitle;
        private Label lblCardCIValue;
        private Label lblCardCISub;
        private Panel cardDoanhThu;
        private Label lblCardDTTitle;
        private Label lblCardDTValue;
        private Label lblCardDTSub;
        private Panel pnlRecentBox;
        private Label lblRecentTitle;
        private Button btnLamMoi;
        private DataGridView dgvGanDay;
        private System.Windows.Forms.Timer timerClock;
    }
}