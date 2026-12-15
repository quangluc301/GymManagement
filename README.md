# 🏋️ GymManagement

Ứng dụng desktop quản lý phòng tập gym, được xây dựng bằng **C#**, **Windows Forms trên .NET 10** và **SQL Server**. Ứng dụng hỗ trợ quản lý hội viên, gói tập, đăng ký thẻ, tạo thẻ QR và điểm danh bằng webcam hoặc nhập mã.

## ✨ Tính năng

- **Đăng nhập:** tài khoản nhân viên và quản trị viên; mật khẩu được băm bằng PBKDF2-SHA256.
- **Quản lý hội viên:** thêm, sửa, xóa, tìm kiếm và kiểm tra dữ liệu hội viên.
- **Quản lý gói tập:** cấu hình gói, thời hạn, giá và trạng thái kinh doanh.
- **Đăng ký gói:** đăng ký hoặc gia hạn gói hội viên và tính ngày hết hạn.
- **Thẻ hội viên QR:** tạo thẻ có mã QR, xem trước và lưu dưới dạng ảnh PNG.
- **Điểm danh:** quét QR bằng webcam hoặc nhập mã hội viên/số điện thoại; kiểm tra trạng thái gói và lưu lịch sử check-in.
- **Tài khoản nhân viên:** quản lý tài khoản, vai trò và trạng thái hoạt động.

## 🧰 Công nghệ

- .NET 10 (`net10.0-windows`), C# và Windows Forms
- SQL Server hoặc SQL Server Express LocalDB
- Entity Framework Core 9 với SQL Server provider
- [QRCoder](https://www.nuget.org/packages/QRCoder) để tạo QR
- AForge.Video và AForge.Video.DirectShow để lấy hình ảnh từ webcam
- ZXing.Net để giải mã QR

## 📁 Cấu trúc dự án

```text
.
├── GymManagement.slnx
├── .gitignore
└── GymManagement/
    ├── Data/
    │   ├── Database_QuanLyPhongGym.sql
    │   └── GymDbContext.cs
    ├── Forms/          # Đăng nhập, trang chủ và các màn hình nghiệp vụ
    ├── Models/         # Hội viên, gói tập, đăng ký, điểm danh, tài khoản
    ├── Utils/          # Băm mật khẩu, QR và kiểm tra dữ liệu
    ├── GymManagement.csproj
    └── Program.cs
```

## 🚀 Yêu cầu

- Windows 10/11
- .NET 10 SDK
- SQL Server Express LocalDB (được cài cùng Visual Studio) hoặc một SQL Server instance
- Webcam, nếu muốn điểm danh bằng QR trực tiếp

## ⚙️ Cài đặt và chạy

### 1. Lấy mã nguồn và khôi phục thư viện

Mở `GymManagement.slnx` trong Visual Studio 2026 hoặc chạy từ thư mục gốc repository:

```powershell
dotnet restore .\GymManagement.slnx
```

### 2. Tạo cơ sở dữ liệu

Mở và chạy `GymManagement/Data/Database_QuanLyPhongGym.sql` bằng SQL Server Management Studio (SSMS) hoặc công cụ SQL Server tương đương. Script tạo database `QuanLyPhongGym` cùng các bảng và dữ liệu mẫu.

> **Cảnh báo:** Script sẽ xóa database `QuanLyPhongGym` hiện có trước khi tạo lại. Không chạy trên database chứa dữ liệu cần giữ; hãy sao lưu trước.

### 3. Cấu hình kết nối

Ứng dụng đọc chuỗi kết nối từ biến môi trường `QUANLYPHONGGYM_CONNECTION`. Nếu không đặt biến này, ứng dụng mặc định kết nối tới SQL Server LocalDB:

```text
Server=(localdb)\MSSQLLocalDB;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;
```

Để sử dụng LocalDB trong PowerShell:

```powershell
$env:QUANLYPHONGGYM_CONNECTION = 'Server=(localdb)\MSSQLLocalDB;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet run --project .\GymManagement\GymManagement.csproj
```

Với SQL Server Express, thay bằng instance phù hợp trên máy, ví dụ:

```powershell
$env:QUANLYPHONGGYM_CONNECTION = 'Server=localhost\SQLEXPRESS;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;'
dotnet run --project .\GymManagement\GymManagement.csproj
```

> Đặt tên database trong chuỗi kết nối là `QuanLyPhongGym` (không phân biệt chữ hoa/thường theo cấu hình SQL Server thông thường). Biến môi trường được đặt trong cửa sổ PowerShell hiện tại; đặt lại nếu mở cửa sổ mới.

Bạn cũng có thể mở solution trong Visual Studio, chọn project `GymManagement` làm project khởi chạy rồi nhấn **F5**.

### 4. Đăng nhập và dùng thử

Script cơ sở dữ liệu thêm hai tài khoản mẫu: `admin` và `nhanvien`, cùng dữ liệu hội viên/gói tập minh họa. Mật khẩu mẫu được lưu dưới dạng hash trong script; hãy dùng thông tin đăng nhập được cấp cho môi trường của bạn và đổi thông tin mẫu trước khi sử dụng thực tế.

Quy trình cơ bản:

1. Đăng nhập vào ứng dụng.
2. Tạo hội viên trong mục **Hội viên**.
3. Chọn hội viên và gói tập trong mục **Đăng ký gói**; lưu ảnh thẻ QR nếu cần.
4. Mở mục **Điểm danh**, bật camera để quét QR hoặc nhập mã hội viên/số điện thoại.

## 🧪 Build

Từ thư mục gốc repository:

```powershell
dotnet build .\GymManagement.slnx
```

## 🔐 Lưu ý bảo mật

- Không đưa chuỗi kết nối có thông tin đăng nhập, mật khẩu thật hoặc dữ liệu cá nhân thật vào Git.
- Dữ liệu trong script SQL chỉ dành cho mục đích khởi tạo/thử nghiệm. Thay tài khoản và dữ liệu mẫu trước khi triển khai.
- Chuỗi kết nối SQL Server có thể được cung cấp qua biến môi trường `QUANLYPHONGGYM_CONNECTION`; tránh ghi thông tin xác thực trực tiếp vào mã nguồn.

## 📄 Giấy phép

Chưa khai báo giấy phép. Hãy liên hệ chủ dự án trước khi sử dụng hoặc phân phối lại nếu bạn cần quyền sử dụng rõ ràng.
