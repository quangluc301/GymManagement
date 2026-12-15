namespace GymManagement.Models;

public sealed class TaiKhoan
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public string HoTenNV { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public bool TrangThai { get; set; } = true;
    public ICollection<DangKyGoi> DangKyGois { get; set; } = new List<DangKyGoi>();
}