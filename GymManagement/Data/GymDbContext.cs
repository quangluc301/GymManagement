using Microsoft.EntityFrameworkCore;
using GymManagement.Models;

namespace GymManagement.Data;

public sealed class GymDbContext : DbContext
{
// Khai báo bảng
    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<GoiTap> GoiTaps => Set<GoiTap>();
    public DbSet<HoiVien> HoiViens => Set<HoiVien>();
    public DbSet<DangKyGoi> DangKyGois => Set<DangKyGoi>();
    public DbSet<DiemDanh> DiemDanhs => Set<DiemDanh>();
    // Kết nối Database
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            //var connectionString = Environment.GetEnvironmentVariable("QUANLYPHONGGYM_CONNECTION")
            //    ?? @"Server=ADMIN\SQLEXPRESS;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;";
            //optionsBuilder.UseSqlServer(connectionString, options => options.CommandTimeout(10));

            var connectionString = Environment.GetEnvironmentVariable("QUANLYPHONGGYM_CONNECTION")
                ?? @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyPhongGym;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString, options => options.CommandTimeout(10));
        }
    }
    // Khai báo khóa chính và quan hệ giữa các bảng
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan").HasKey(x => x.TenDangNhap);
        modelBuilder.Entity<GoiTap>().ToTable("GoiTap").HasKey(x => x.MaGoi);
        modelBuilder.Entity<HoiVien>().ToTable("HoiVien").HasKey(x => x.MaHV);

        // Khai báo khóa ngoại
        modelBuilder.Entity<DangKyGoi>(e =>
        {
            e.ToTable("DangKyGoi").HasKey(x => x.MaDK);
            e.HasOne(x => x.HoiVien).WithMany(x => x.DangKyGois).HasForeignKey(x => x.MaHV);
            e.HasOne(x => x.GoiTap).WithMany(x => x.DangKyGois).HasForeignKey(x => x.MaGoi);
            e.HasOne(x => x.TaiKhoan).WithMany(x => x.DangKyGois).HasForeignKey(x => x.NguoiTao);
        });

        modelBuilder.Entity<DiemDanh>(e =>
        {
            e.ToTable("DiemDanh").HasKey(x => x.MaDD);
            e.HasOne(x => x.HoiVien).WithMany(x => x.DiemDanhs).HasForeignKey(x => x.MaHV);
        });
    }
}