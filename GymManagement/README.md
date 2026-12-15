🏋️ GymManagement - Hệ Thống Quản Lý Phòng Tập Gym

Ứng dụng Desktop quản lý phòng tập Gym xây dựng trên nền tảng .NET 10 (Windows Forms) kết hợp Entity Framework Core và SQL Server LocalDB. Hệ thống hỗ trợ đầy đủ nghiệp vụ từ quản lý hội viên, gói tập, đăng ký thẻ, tạo thẻ QR tự động cho đến điểm danh bằng Camera quét mã QR thời gian thực.

✨ Tính Năng Chính

Đăng nhập & Phân quyền hệ thống (DangNhap, TrangChu)

Xác thực tài khoản nhân viên / quản trị viên với mật khẩu mã hóa (PasswordHelper).

Điều hướng giao diện trực quan theo từng phân hệ chức năng.

Quản lý Hội viên (FrmHoiVien)

Thêm, sửa, xóa, tìm kiếm thông tin hội viên (Mã HV, Họ tên, SĐT, Giới tính, Ngày sinh, Trạng thái).

Kiểm tra hợp lệ dữ liệu đầu vào (ValidationHelper).

Quản lý Gói tập (FrmGoiTap)

Thiết lập các gói tập (Gói ngày, gói tháng, gói năm, PT...) kèm thời hạn sử dụng và mức giá.

Đăng ký Gói tập & Cấp Thẻ QR (FrmDangKyGoi, QrHelper)

Đăng ký gói mới hoặc gia hạn gói tập cho hội viên, tự động tính ngày hết hạn.

Tự động khởi tạo Thẻ Hội Viên tích hợp mã QR ngay sau khi đăng ký thành công, hỗ trợ xem trước và xuất file ảnh .PNG để in thẻ hoặc gửi cho khách hàng.

Điểm danh Hội viên thông minh (FrmDiemDanh)

Quét mã QR trực tiếp qua Webcam: Tự động nhận diện mã QR trên thẻ/điện thoại hội viên, phát âm thanh thông báo và ghi nhận lượt check-in.

Nhập mã nhanh: Hỗ trợ nhập trực tiếp Mã hội viên hoặc Số điện thoại và nhấn Enter (tương thích với máy quét mã vạch cầm tay USB).

Kiểm tra trạng thái thẻ tự động: Cảnh báo ngay lập tức nếu thẻ hội viên đã hết hạn hoặc chưa đăng ký gói tập.

Theo dõi lịch sử điểm danh trong ngày và toàn bộ lịch sử ra/vào phòng tập.

Quản lý Tài khoản Nhân viên (FrmTaiKhoan)

Quản lý danh sách tài khoản đăng nhập hệ thống (TenDangNhap, HoTenNV, vai trò, trạng thái hoạt động).

🛠️ Công Nghệ & Thư Viện Sử Dụng

Nền tảng: .NET 10.0 (net10.0-windows) - C# Windows Forms

Cơ sở dữ liệu: SQL Server LocalDB / SQL Server

ORM: Entity Framework Core (Microsoft.EntityFrameworkCore.SqlServer)

Thư viện NuGet tích hợp:

QRCoder: Tạo hình ảnh mã QR và thiết kế thẻ hội viên.

AForge.Video & AForge.Video.DirectShow: Kết nối và thu luồng hình ảnh từ Webcam.

ZXing.Net & ZXing.Net.Bindings.Windows.Compatibility: Giải mã QR Code từ khung hình Camera theo thời gian thực.

📂 Cấu Trúc Thư Mục Dự Án

GymManagement/
├── Data/                   # Cấu hình DbContext kết nối SQL Server
├── Forms/                  # Giao diện và xử lý nghiệp vụ các màn hình
│   ├── DangNhap.cs         # Màn hình đăng nhập
│   ├── TrangChu.cs         # Giao diện điều hướng chính
│   ├── FrmHoiVien.cs       # Quản lý hội viên
│   ├── FrmGoiTap.cs        # Quản lý gói tập
│   ├── FrmDangKyGoi.cs     # Đăng ký gói tập & xuất thẻ QR
│   ├── FrmDiemDanh.cs      # Điểm danh bằng Camera QR / nhập mã
│   └── FrmTaiKhoan.cs      # Quản lý tài khoản nhân viên
├── Models/                 # Các thực thể dữ liệu (Entity Models)
│   ├── HoiVien.cs
│   ├── GoiTap.cs
│   ├── DangKyGoi.cs
│   ├── DiemDanh.cs
│   └── TaiKhoan.cs
├── Utils/                  # Các lớp tiện ích dùng chung
│   ├── PasswordHelper.cs   # Mã hóa & kiểm tra mật khẩu
│   ├── QRHelper.cs         # Tạo ảnh QR & thẻ hội viên
│   └── ValidationHelper.cs # Kiểm tra định dạng SĐT, dữ liệu nhập
└── Program.cs              # Điểm khởi chạy ứng dụng


🚀 Hướng Dẫn Cài Đặt & Chạy Dự Án

1. Yêu cầu môi trường

Visual Studio 2022 (phiên bản hỗ trợ .NET 10 SDK) hoặc Visual Studio 2026.

.NET 10.0 SDK.

SQL Server hoặc SQL Server Express LocalDB.

Webcam (tùy chọn, dùng để test tính năng quét mã QR).

2. Các bước cài đặt

Mở dự án: Mở file GymManagement.sln bằng Visual Studio.

Khôi phục gói NuGet: Visual Studio sẽ tự động tải các gói cần thiết, hoặc chạy lệnh sau trong Package Manager Console:

dotnet restore


Cấu hình chuỗi kết nối Database:

Kiểm tra chuỗi kết nối trong thư mục Data/ (hoặc App.config / appsettings.json tùy cấu hình hiện tại của bạn) để đảm bảo trỏ đúng tới instance SQL Server trên máy.

Chạy script tạo database hoặc cập nhật migration (nếu dùng EF Core Migrations):

Update-Database


Chạy ứng dụng: Nhấn F5 hoặc nút Start trên thanh công cụ Visual Studio.

📋 Quy Trình Sử Dụng Nhanh

Đăng nhập vào hệ thống bằng tài khoản quản trị/nhân viên.

Vào mục Hội viên để thêm thông tin khách hàng mới (ví dụ mã HV001).

Vào mục Đăng ký gói, chọn hội viên và gói tập -> bấm Đăng ký. Cửa sổ Thẻ QR Hội Viên sẽ tự động hiển thị để lưu thành ảnh .PNG.

Chuyển sang mục Điểm danh:

Bấm 📷 Bật Cam và đưa ảnh mã QR vào trước camera, hoặc

Nhập trực tiếp HV001 (hoặc SĐT) vào ô nhập mã và nhấn Enter để hoàn tất check-in.

Chạy kết nối với SQL

LocalDB:
set QUANLYPHONGGYM_CONNECTION=Server=(localdb)\MSSQLLocalDB;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;
dotnet run

SQL Server:
set QUANLYPHONGGYM_CONNECTION=Server=localhost\SQLEXPRESS;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;
dotnet run