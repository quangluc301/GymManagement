namespace GymManagement.Models;

public sealed class GoiTap
{
    public int MaGoi { get; set; }
    public string TenGoi { get; set; } = string.Empty;
    public int ThoiHanNgay { get; set; }
    public decimal GiaTien { get; set; }
    public string? MoTa { get; set; }
    public bool TrangThai { get; set; } = true;
    public ICollection<DangKyGoi> DangKyGois { get; set; } = new List<DangKyGoi>();
}