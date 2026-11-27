using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using ToyShop.Data.Models.Entity;
using ToyShopStorageManagementApplication.Models.SanPham;
namespace ToyShopStorageManagementApplication.Data
{
    public class ToyShopDbContext : DbContext
    {
        public ToyShopDbContext()
        {
                
        }
        public ToyShopDbContext(DbContextOptions<ToyShopDbContext> options) : base(options)
        {

        }
        public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
        public DbSet<NhanVien> NhanViens => Set<NhanVien>();
        public DbSet<NhomSanPham> NhomSanPhams => Set<NhomSanPham>();
        public DbSet<LoaiSanPham> LoaiSanPhams => Set<LoaiSanPham>();
        public DbSet<SanPham> SanPhams => Set<SanPham>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

                optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            }
        }
    }
}
