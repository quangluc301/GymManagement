namespace GymManagement.Models;

public sealed class DangKyGoi
{
    public int MaDK { get; set; }
    public string MaHV { get; set; } = string.Empty;
    public int MaGoi { get; set; }
    public string NguoiTao { get; set; } = string.Empty;
    public DateOnly NgayBatDau { get; set; }
    public DateOnly NgayHetHan { get; set; }
    public decimal ThanhTien { get; set; }
    public string? TrangThaiThe { get; set; }
    public HoiVien HoiVien { get; set; } = null!;
    public GoiTap GoiTap { get; set; } = null!;
    public TaiKhoan TaiKhoan { get; set; } = null!;
}