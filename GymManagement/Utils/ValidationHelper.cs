using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.Utils
{
    internal class ValidationHelper
    {
        // Đăng Nhập
        public const string nhapTaiKhoanMatKhau = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
        public const string nhapSaiMatKhau = "Sai tên đăng nhập hoặc mật khẩu!";
        public const string taiKhoanBiKhoa = "Tài khoản này đã bị khóa!";
        public const string dangNhapThanhCong = "Đăng nhập thành công!";

        // SQL
        public const string loiKetNoiCSDL = "Lỗi kết nối CSDL:";

        // Trang chủ
        public const string loiTaiDuLieuTongQuan = "Lỗi tải dữ liệu tổng quan:";
        public const string dangXuat = "Bạn có chắc muốn đăng xuất khỏi hệ thống?";

        // Đăng ký gói
        public const string loiTaiDuLieuDangKy = "Lỗi tải dữ liệu đăng ký:";
        public const string chonHoiVienVaGoiTap = "Vui lòng chọn đầy đủ Hội viên và Gói tập!";
        public const string ngayHetHanKhongHopLe = "Ngày hết hạn phải lớn hơn hoặc bằng ngày bắt đầu!";
        public const string dangKyThanhCong = "Đăng ký gói tập thành công!";
        public const string loiDangKyGoiTap = "Lỗi đăng ký gói tập:";
        public const string capnNhatThanhCong = "Cập nhật phiếu đăng ký thành công!";
        public const string loiCapNhatDangKyGoiTap = "Lỗi cập nhật phiếu đăng ký:";
        public const string xacNhanXoa = "Bạn có chắc chắn muốn xóa phiếu đăng ký: ";
        public const string xoa = "Đã xóa phiếu đăng ký!";
        public const string loiXoaDangKyGoiTap = "Lỗi xóa phiếu đăng ký:";
        public const string luuAnhQR = "Đã lưu ảnh thẻ QR:";

        // Điểm danh
        public const string nhapSoDienThoai = "Vui lòng nhập số điện thoại!";
    }
}
