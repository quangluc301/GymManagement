namespace GymManagement.Models;

public sealed class DiemDanh
{
    public int MaDD { get; set; }
    public string MaHV { get; set; } = string.Empty;
    public DateTime ThoiGianCheckIn { get; set; } = DateTime.Now;
    public string TrangThaiCheckIn { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
    public HoiVien HoiVien { get; set; } = null!;
}