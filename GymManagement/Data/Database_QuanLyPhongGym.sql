USE master;
GO
IF DB_ID(N'QuanLyPhongGym') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyPhongGym SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyPhongGym;
END;
GO

IF DB_ID(N'QuanLyPhongGym') IS NULL
    CREATE DATABASE QuanLyPhongGym;
GO

USE QuanLyPhongGym;
GO

IF OBJECT_ID(N'dbo.DiemDanh', N'U') IS NULL
BEGIN
-- Tài Khoản
    CREATE TABLE dbo.TaiKhoan
    (
        TenDangNhap varchar(50)   NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        MatKhau     nvarchar(256) NOT NULL,
        HoTenNV     nvarchar(100) NOT NULL,
        VaiTro      nvarchar(20)  NOT NULL,
        TrangThai   bit           NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT (1),
        CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien'))
    );
-- Gói tập
    CREATE TABLE dbo.GoiTap
    (
        MaGoi       int IDENTITY(1,1) NOT NULL CONSTRAINT PK_GoiTap PRIMARY KEY,
        TenGoi      nvarchar(100)     NOT NULL,
        ThoiHanNgay int               NOT NULL,
        GiaTien     decimal(18,0)     NOT NULL,
        MoTa        nvarchar(255)     NULL,
        TrangThai   bit               NOT NULL CONSTRAINT DF_GoiTap_TrangThai DEFAULT (1),
        CONSTRAINT CK_GoiTap_ThoiHanNgay CHECK (ThoiHanNgay > 0),
        CONSTRAINT CK_GoiTap_GiaTien CHECK (GiaTien >= 0)
    );
-- Hội viên
    CREATE TABLE dbo.HoiVien
    (
        MaHV        varchar(20)   NOT NULL CONSTRAINT PK_HoiVien PRIMARY KEY,
        HoTen       nvarchar(100) NOT NULL,
        GioiTinh    nvarchar(10)  NULL,
        SoDienThoai varchar(15)   NOT NULL,
        NgaySinh    date          NULL,
        NgayTao     datetime2     NOT NULL CONSTRAINT DF_HoiVien_NgayTao DEFAULT (GETDATE()),
        LoaiNguoi   nvarchar(max) NOT NULL CONSTRAINT DF_HoiVien_LoaiNguoi DEFAULT (N'HoiVien'),
        CONSTRAINT UQ_HoiVien_SoDienThoai UNIQUE (SoDienThoai)
    );
-- Đăng ký gói tập
    CREATE TABLE dbo.DangKyGoi
    (
        MaDK         int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DangKyGoi PRIMARY KEY,
        MaHV         varchar(20)       NOT NULL,
        MaGoi        int               NOT NULL,
        NguoiTao     varchar(50)       NOT NULL,
        NgayBatDau   date              NOT NULL,
        NgayHetHan   date              NOT NULL,
        ThanhTien    decimal(18,0)     NOT NULL,
        TrangThaiThe nvarchar(50)      NULL,
        CONSTRAINT FK_DangKyGoi_HoiVien  FOREIGN KEY (MaHV)     REFERENCES dbo.HoiVien(MaHV),
        CONSTRAINT FK_DangKyGoi_GoiTap   FOREIGN KEY (MaGoi)    REFERENCES dbo.GoiTap(MaGoi),
        CONSTRAINT FK_DangKyGoi_TaiKhoan FOREIGN KEY (NguoiTao) REFERENCES dbo.TaiKhoan(TenDangNhap)
    );
-- Điểm danh
    CREATE TABLE dbo.DiemDanh
    (
        MaDD             int IDENTITY(1,1) NOT NULL CONSTRAINT PK_DiemDanh PRIMARY KEY,
        MaHV             varchar(20)       NOT NULL,
        ThoiGianCheckIn  datetime2         NOT NULL CONSTRAINT DF_DiemDanh_ThoiGian DEFAULT (GETDATE()),
        TrangThaiCheckIn nvarchar(50)      NOT NULL,
        GhiChu           nvarchar(200)     NULL,
        CONSTRAINT FK_DiemDanh_HoiVien FOREIGN KEY (MaHV) REFERENCES dbo.HoiVien(MaHV)
    );
END;
GO

-- DỮ LIỆU MẪU

-- TaiKhoan
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan)
BEGIN
    INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhau, HoTenNV, VaiTro) VALUES
    ('admin',    N'pbkdf2-sha256$120000$p/lADOV6pDVuqJ2LfCkvtw==$82WXD2ALuHNJvLd/JC4bPNIIY3m8nEKXTQMH+7iMeiY=', N'Quản trị viên',    N'Admin'),
    ('nhanvien', N'pbkdf2-sha256$120000$p/lADOV6pDVuqJ2LfCkvtw==$82WXD2ALuHNJvLd/JC4bPNIIY3m8nEKXTQMH+7iMeiY=', N'Nhân viên lễ tân', N'NhanVien');
END;
GO

-- GoiTap
IF NOT EXISTS (SELECT 1 FROM dbo.GoiTap)
BEGIN
    INSERT INTO dbo.GoiTap (TenGoi, ThoiHanNgay, GiaTien, MoTa, TrangThai) VALUES
    (N'Gym 1 tháng',        30,  300000,  N'Tập gym không giới hạn trong 30 ngày', 1),
    (N'Gym 3 tháng',        90,  800000,  N'Tập gym không giới hạn trong 90 ngày', 1),
    (N'Gym 6 tháng',        180, 1500000, N'Tập gym không giới hạn trong 180 ngày', 1),
    (N'Gym 12 tháng',       365, 2800000, N'Tập gym không giới hạn trong 365 ngày', 1),
    (N'Yoga 1 tháng',       30,  400000,  N'Lớp yoga theo lịch trong 30 ngày', 1),
    (N'Yoga 3 tháng',       90,  1100000, N'Lớp yoga theo lịch trong 90 ngày', 1),
    (N'Gói tuần',           7,   150000,  N'Tập thử 7 ngày', 1),
    (N'PT 1 tháng',         30,  2000000, N'Có huấn luyện viên cá nhân kèm 1 tháng', 1),
    (N'Gói sinh viên 3 tháng', 90, 600000, N'Ưu đãi cho sinh viên, cần thẻ sinh viên', 1),
    (N'Combo cặp đôi 3 tháng', 90, 1400000, N'Đăng ký 2 người (đã ngừng kinh doanh)', 0);
END;
GO

-- HoiVien
IF NOT EXISTS (SELECT 1 FROM dbo.HoiVien)
BEGIN
    INSERT INTO dbo.HoiVien (MaHV, HoTen, GioiTinh, SoDienThoai, NgaySinh) VALUES
    ('HV001', N'Nguyễn Văn An',     N'Nam', '0901234567', '2000-05-10'),
    ('HV002', N'Trần Thị Bình',     N'Nữ',  '0912345678', '1998-08-20'),
    ('HV003', N'Lê Hoàng Cường',    N'Nam', '0923456789', '1995-02-14'),
    ('HV004', N'Phạm Thị Dung',     N'Nữ',  '0934567890', '2001-11-03'),
    ('HV005', N'Hoàng Minh Đức',    N'Nam', '0945678901', '1993-07-25'),
    ('HV006', N'Vũ Thị Hà',         N'Nữ',  '0956789012', '1999-12-30'),
    ('HV007', N'Đặng Quốc Huy',     N'Nam', '0967890123', '2003-03-18'),
    ('HV008', N'Bùi Thị Lan',       N'Nữ',  '0978901234', '1996-09-09'),
    ('HV009', N'Ngô Thanh Nam',     N'Nam', '0989012345', '2004-01-22'),
    ('HV010', N'Đỗ Thùy Linh',      N'Nữ',  '0990123456', '1997-06-15');
END;
GO

-- DangKyGoi
IF NOT EXISTS (SELECT 1 FROM dbo.DangKyGoi)
BEGIN
    INSERT INTO dbo.DangKyGoi (MaHV, MaGoi, NguoiTao, NgayBatDau, NgayHetHan, ThanhTien, TrangThaiThe)
    SELECT v.MaHV, g.MaGoi, v.NguoiTao, s.BatDau, e.HetHan, g.GiaTien,
           CASE WHEN e.HetHan >= CAST(GETDATE() AS date) THEN N'Còn hạn' ELSE N'Hết hạn' END
    FROM (VALUES
        ('HV001', N'Gym 3 tháng',           'admin',    20),
        ('HV002', N'Gym 1 tháng',           'nhanvien', 10),
        ('HV003', N'Gym 12 tháng',          'admin',    100),
        ('HV004', N'Gym 1 tháng',           'nhanvien', 45),
        ('HV005', N'Yoga 3 tháng',          'nhanvien', 30),
        ('HV006', N'Gym 6 tháng',           'admin',    60),
        ('HV007', N'Gói tuần',              'nhanvien', 20),
        ('HV008', N'PT 1 tháng',            'admin',    5),
        ('HV009', N'Gói sinh viên 3 tháng', 'nhanvien', 50),
        ('HV010', N'Yoga 1 tháng',          'admin',    40)
    ) AS v(MaHV, TenGoi, NguoiTao, NgayTruoc)
    JOIN dbo.GoiTap g ON g.TenGoi = v.TenGoi
    CROSS APPLY (SELECT DATEADD(DAY, -v.NgayTruoc, CAST(GETDATE() AS date)) AS BatDau) s
    CROSS APPLY (SELECT DATEADD(DAY, g.ThoiHanNgay, s.BatDau) AS HetHan) e;
END;
GO

-- DiemDanh
IF NOT EXISTS (SELECT 1 FROM dbo.DiemDanh)
BEGIN
    INSERT INTO dbo.DiemDanh (MaHV, ThoiGianCheckIn, TrangThaiCheckIn, GhiChu)
    SELECT v.MaHV,
           DATEADD(HOUR, v.Gio, CAST(DATEADD(DAY, -v.NgayTruoc, CAST(GETDATE() AS date)) AS datetime2)),
           v.TrangThai, v.GhiChu
    FROM (VALUES
        ('HV001', 0, 7,  N'Hợp lệ',              N'Còn 70 ngày sử dụng.'),
        ('HV002', 0, 8,  N'Hợp lệ',              N'Còn 20 ngày sử dụng.'),
        ('HV003', 1, 18, N'Hợp lệ',              N'Còn 266 ngày sử dụng.'),
        ('HV004', 2, 9,  N'Từ chối do hết hạn',  N'Từ chối do chưa có gói tập còn hạn.'),
        ('HV005', 1, 6,  N'Hợp lệ',              N'Còn 61 ngày sử dụng.'),
        ('HV006', 3, 19, N'Hợp lệ',              N'Còn 123 ngày sử dụng.'),
        ('HV007', 1, 17, N'Từ chối do hết hạn',  N'Từ chối do chưa có gói tập còn hạn.'),
        ('HV008', 0, 10, N'Hợp lệ',              N'Còn 25 ngày sử dụng.'),
        ('HV009', 2, 20, N'Hợp lệ',              N'Còn 42 ngày sử dụng.'),
        ('HV010', 0, 11, N'Từ chối do hết hạn',  N'Từ chối do chưa có gói tập còn hạn.')
    ) AS v(MaHV, NgayTruoc, Gio, TrangThai, GhiChu);
END;
GO