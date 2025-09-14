using Microsoft.EntityFrameworkCore;
using QuanLyPhongNet.DTO;

namespace QuanLyPhongNet.Common
{
    public class QuanLyPhongNetDbContext : DbContext
    {
        public QuanLyPhongNetDbContext(DbContextOptions<QuanLyPhongNetDbContext> options)
            : base(options)
        {
        }

        // Thêm các DbSet cho từng bảng dữ liệu
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillDetail> BillDetails { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<GroupUser> GroupUsers { get; set; }
        public DbSet<GroupClient> GroupClients { get; set; }
        public DbSet<HourPrice> HourPrices { get; set; }
        public DbSet<CustomerLevel> CustomerLevels { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }
        public DbSet<ServiceOrder> ServiceOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình cho bảng Clients
            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.ClientID);
                entity.Property(e => e.ClientName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Status).HasDefaultValue("OFFLINE");
                entity.Property(e => e.TotalPlayTime).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CurrentSessionTime).HasColumnType("decimal(18,2)");
            });

            // Cấu hình cho bảng Bills
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasKey(e => e.BillID);
                entity.Property(e => e.PriceTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PlayTimeHours).HasColumnType("decimal(18,2)");
                entity.Property(e => e.HourlyRate).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ServiceTotal).HasColumnType("decimal(18,2)");
            });

            // Cấu hình cho bảng BillDetails
            modelBuilder.Entity<BillDetail>(entity =>
            {
                entity.HasKey(e => e.BillDetailID);
                entity.Property(e => e.ProductType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            });

            // Cấu hình cho bảng GameSessions
            modelBuilder.Entity<GameSession>(entity =>
            {
                entity.HasKey(e => e.SessionID);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.HourlyRate).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasDefaultValue("ACTIVE");
            });

            // Cấu hình cho bảng HourPrices
            modelBuilder.Entity<HourPrice>(entity =>
            {
                entity.HasKey(e => e.HourPriceID);
                entity.Property(e => e.PricePerHour).HasColumnType("decimal(18,2)");
                entity.Property(e => e.MinTotalSpent).HasColumnType("decimal(18,2)");
            });

            // Cấu hình cho bảng ServiceOrders
            modelBuilder.Entity<ServiceOrder>(entity =>
            {
                entity.HasKey(e => e.OrderID);
                entity.Property(e => e.ProductType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OrderTime).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.UserName).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("PENDING");
            });

            // Cấu hình cho bảng CustomerLevels
            modelBuilder.Entity<CustomerLevel>(entity =>
            {
                entity.HasKey(e => e.CustomerLevelID);
                entity.Property(e => e.LevelName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MinSpent).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5,2)");
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // Cấu hình cho bảng Foods
            modelBuilder.Entity<Food>(entity =>
            {
                entity.HasKey(e => e.FoodID);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CategoryName).HasMaxLength(100);
                entity.Property(e => e.PriceUnit).HasColumnType("decimal(18,2)");
                entity.Property(e => e.UnitLot).HasMaxLength(50);
            });

            // Cấu hình cho bảng Drinks
            modelBuilder.Entity<Drink>(entity =>
            {
                entity.HasKey(e => e.DrinkID);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CategoryName).HasMaxLength(100);
                entity.Property(e => e.PriceUnit).HasColumnType("decimal(18,2)");
                entity.Property(e => e.UnitLot).HasMaxLength(50);
            });

            // Cấu hình cho bảng Cards
            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasKey(e => e.CardID);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CategoryName).HasMaxLength(100);
                entity.Property(e => e.PriceUnit).HasColumnType("decimal(18,2)");
                entity.Property(e => e.UnitLot).HasMaxLength(50);
            });

            // Cấu hình cho bảng Members
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.MemberID);
                entity.Property(e => e.AccountName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
                entity.Property(e => e.GroupUserName).HasMaxLength(50);
                entity.Property(e => e.TimeInAccount).HasColumnType("time");
                entity.Property(e => e.CurrentMoney).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("ACTIVE");
            });
        }
    }
}

