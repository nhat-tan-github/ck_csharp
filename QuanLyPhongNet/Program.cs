using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongNet.Common;
using Microsoft.Extensions.Configuration;

namespace QuanLyPhongNet
{
    static class Program
    {
        public static QuanLyPhongNetDbContext DbContext { get; private set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Đọc cấu hình
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            // Khởi tạo DbContext
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? 
                "Server=localhost;Database=QuanLyPhongNet;Trusted_Connection=true;TrustServerCertificate=true;";
            
            var optionsBuilder = new DbContextOptionsBuilder<QuanLyPhongNetDbContext>();
            optionsBuilder.UseSqlServer(connectionString);
            DbContext = new QuanLyPhongNetDbContext(optionsBuilder.Options);

            // Kiểm tra kết nối database trước khi chạy ứng dụng
            try
            {
                DbContext.Database.EnsureCreated();
                Console.WriteLine("Database connection successful!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối database: {ex.Message}\n\nHãy kiểm tra:\n1. SQL Server đã được cài đặt và chạy\n2. Connection string trong appsettings.json\n3. Database đã được tạo", 
                    "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Bắt đầu với màn hình đăng nhập
            Application.Run(new LoginGUI());
        }
    }
}
