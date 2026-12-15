namespace GymManagement.Models;

public sealed class HoiVien
{
    public string MaHV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string? GioiTinh { get; set; }
    public string SoDienThoai { get; set; } = string.Empty;
    public DateOnly? NgaySinh { get; set; }
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public string LoaiNguoi { get; set; } = "HoiVien";
    public ICollection<DangKyGoi> DangKyGois { get; set; } = new List<DangKyGoi>();
    public ICollection<DiemDanh> DiemDanhs { get; set; } = new List<DiemDanh>();
}