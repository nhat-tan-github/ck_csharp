using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuanLyPhongNet.Common
{
    public class QuanLyPhongNetDbContextFactory : IDesignTimeDbContextFactory<QuanLyPhongNetDbContext>
    {
        public QuanLyPhongNetDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<QuanLyPhongNetDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost;Database=QuanLyPhongNet;Trusted_Connection=true;TrustServerCertificate=true;");
            
            return new QuanLyPhongNetDbContext(optionsBuilder.Options);
        }
    }
}
