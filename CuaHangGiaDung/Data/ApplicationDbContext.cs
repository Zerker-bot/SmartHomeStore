using CuaHangGiaDung.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CuaHangGiaDung.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<OrderStatusLog> OrderStatusLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {

            base.OnModelCreating(builder);
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();

                if (tableName != null && tableName.StartsWith("AspNet"))
                {
                    entityType.SetTableName(tableName.Substring(6));
                }
            }
            builder.Entity<OrderItem>()
                           .HasKey(oi => new { oi.OrderId, oi.ProductId });

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId);

            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.ShippingFee)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.Discount)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);

        

            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<OrderStatusLog>(entity =>
            {
                entity.ToTable("OrderStatusLogs");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.ChangedBy)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Note)
                    .HasMaxLength(1000);

                entity.Property(e => e.ChangedAt)
                    .HasDefaultValueSql("GETDATE()"); 

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.StatusLogs)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole()
                {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                },
                new IdentityRole()
                {
                    Id = "2",
                    Name = "Staff",
                    NormalizedName = "STAFF",
                },
                new IdentityRole()
                {
                    Id = "3",
                    Name = "Customer",
                    NormalizedName = "CUSTOMER",
                }             
            );

            builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Điều hòa, máy sưởi thông minh", Description = "Thiết bị kiểm soát nhiệt độ và chất lượng không khí thông minh." },
            new Category { Id = 2, Name = "Camera, khóa cửa thông minh", Description = "Thiết bị an ninh và bảo mật nhà ở thông minh." },
            new Category { Id = 3, Name = "Đèn LED, công tắc điều khiển", Description = "Thiết bị chiếu sáng và kiểm soát điện năng thông minh." },
            new Category { Id = 4, Name = "Loa, TV, hệ thống âm thanh", Description = "Thiết bị giải trí đa phương tiện thông minh." }
            );
            // --- Seed Brands ---
            builder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Xiaomi", Description = "Thương hiệu điện tử tiêu dùng toàn cầu" },
                new Brand { Id = 2, Name = "Philips Hue", Description = "Giải pháp chiếu sáng thông minh" },
                new Brand { Id = 3, Name = "Daikin", Description = "Thương hiệu điều hòa nổi tiếng" },
                new Brand { Id = 4, Name = "Samsung", Description = "Hãng công nghệ đa quốc gia" },
                new Brand { Id = 5, Name = "TP‑Link", Description = "Thiết bị mạng & nhà thông minh" },
                new Brand { Id = 6, Name = "Sony", Description = "Thiết bị âm thanh & giải trí cao cấp" },
                new Brand { Id = 7, Name = "LG", Description = "Điện tử tiêu dùng & thiết bị gia đình" }
            );

            // --- Seed Products (20 items) ---
            builder.Entity<Product>().HasData(
                // Category 1 — Điều hòa & Máy sưởi
                new Product { Id = 1, Name = "Xiaomi Smart Air Conditioner 1.5HP", Description = "Điều hòa thông minh – 1.5HP, WiFi, tiết kiệm điện", Price = 12000000m, Cost = 8000000m, IsPublished = true, Stock = 50, CreatedAt = DateTime.UtcNow, CategoryId = 1, BrandId = 1 },
                new Product { Id = 2, Name = "Daikin Smart Heater Panel", Description = "Máy sưởi thông minh Daikin, điều chỉnh nhiệt độ tự động", Price = 9000000m, Cost = 6000000m, IsPublished = true, Stock = 30, CreatedAt = DateTime.UtcNow, CategoryId = 1, BrandId = 3 },
                new Product { Id = 3, Name = "LG Smart Heater 2kW", Description = "Máy sưởi LG 2kW, tiết kiệm năng lượng, có hẹn giờ", Price = 8000000m, Cost = 5500000m, IsPublished = true, Stock = 40, CreatedAt = DateTime.UtcNow, CategoryId = 1, BrandId = 7 },
                new Product { Id = 4, Name = "Samsung WindFree Smart AC", Description = "Điều hòa Samsung WindFree – làm mát không gió lạnh trực tiếp", Price = 15000000m, Cost = 10000000m, IsPublished = true, Stock = 25, CreatedAt = DateTime.UtcNow, CategoryId = 1, BrandId = 4 },
                new Product { Id = 5, Name = "Xiaomi Smart Air Purifier Pro", Description = "Máy lọc không khí + điều hòa nhiệt độ thông minh", Price = 7000000m, Cost = 4500000m, IsPublished = true, Stock = 60, CreatedAt = DateTime.UtcNow, CategoryId = 1, BrandId = 1 },

                // Category 2 — An ninh & Bảo mật
                new Product { Id = 6, Name = "Xiaomi Smart Door Lock Pro", Description = "Khóa cửa vân tay & mã PIN, kết nối app", Price = 4500000m, Cost = 3000000m, IsPublished = true, Stock = 100, CreatedAt = DateTime.UtcNow, CategoryId = 2, BrandId = 1 },
                new Product { Id = 7, Name = "TP‑Link Tapo C225 Security Camera", Description = "Camera IP quay 360°, phát hiện chuyển động", Price = 1200000m, Cost = 800000m, IsPublished = true, Stock = 150, CreatedAt = DateTime.UtcNow, CategoryId = 2, BrandId = 5 },
                new Product { Id = 8, Name = "Samsung Smart Door Lock", Description = "Khóa cửa thông minh Samsung, mở khóa từ xa", Price = 5000000m, Cost = 3200000m, IsPublished = true, Stock = 80, CreatedAt = DateTime.UtcNow, CategoryId = 2, BrandId = 4 },
                new Product { Id = 9, Name = "Xiaomi Security Camera 2K", Description = "Camera an ninh 2K, ghi hình ban đêm", Price = 1500000m, Cost = 900000m, IsPublished = true, Stock = 120, CreatedAt = DateTime.UtcNow, CategoryId = 2, BrandId = 1 },
                new Product { Id = 10, Name = "TP‑Link Smart Door Sensor", Description = "Cảm biến mở cửa thông minh, kết nối app", Price = 300000m, Cost = 150000m, IsPublished = true, Stock = 200, CreatedAt = DateTime.UtcNow, CategoryId = 2, BrandId = 5 },

                // Category 3 — Chiếu sáng & Điện năng
                new Product { Id = 11, Name = "Philips Hue White & Color LED Bulb", Description = "Bóng đèn LED đổi màu, điều chỉnh sáng qua app", Price = 500000m, Cost = 300000m, IsPublished = true, Stock = 300, CreatedAt = DateTime.UtcNow, CategoryId = 3, BrandId = 2 },
                new Product { Id = 12, Name = "TP‑Link Smart Light Switch", Description = "Công tắc thông minh điều khiển từ xa", Price = 400000m, Cost = 250000m, IsPublished = true, Stock = 250, CreatedAt = DateTime.UtcNow, CategoryId = 3, BrandId = 5 },
                new Product { Id = 13, Name = "Xiaomi Smart LED Strip 5m", Description = "Đèn LED dải thông minh, đổi màu, hẹn giờ", Price = 350000m, Cost = 200000m, IsPublished = true, Stock = 200, CreatedAt = DateTime.UtcNow, CategoryId = 3, BrandId = 1 },
                new Product { Id = 14, Name = "Philips Hue LED Panel", Description = "Panel LED trần thông minh, điều chỉnh độ sáng", Price = 1200000m, Cost = 800000m, IsPublished = true, Stock = 100, CreatedAt = DateTime.UtcNow, CategoryId = 3, BrandId = 2 },
                new Product { Id = 15, Name = "TP‑Link Smart Plug Socket", Description = "Ổ cắm thông minh, điều khiển từ xa", Price = 200000m, Cost = 100000m, IsPublished = true, Stock = 400, CreatedAt = DateTime.UtcNow, CategoryId = 3, BrandId = 5 },

                // Category 4 — Giải trí & Âm thanh
                new Product { Id = 16, Name = "Sony Smart Soundbar 5.1", Description = "Soundbar đa kênh, kết nối Bluetooth & WiFi", Price = 6000000m, Cost = 4000000m, IsPublished = true, Stock = 60, CreatedAt = DateTime.UtcNow, CategoryId = 4, BrandId = 6 },
                new Product { Id = 17, Name = "Samsung 55\" Smart TV 4K", Description = "Smart TV 4K, ứng dụng Android, điều khiển từ xa", Price = 15000000m, Cost = 10000000m, IsPublished = true, Stock = 40, CreatedAt = DateTime.UtcNow, CategoryId = 4, BrandId = 4 },
                new Product { Id = 18, Name = "LG OLED Smart TV 48\"", Description = "TV OLED, HDR, WebOS, kết nối Internet", Price = 18000000m, Cost = 12000000m, IsPublished = true, Stock = 30, CreatedAt = DateTime.UtcNow, CategoryId = 4, BrandId = 7 },
                new Product { Id = 19, Name = "Xiaomi Mi Smart Speaker", Description = "Loa thông minh, hỗ trợ điều khiển giọng nói", Price = 1200000m, Cost = 800000m, IsPublished = true, Stock = 200, CreatedAt = DateTime.UtcNow, CategoryId = 4, BrandId = 1 },
                new Product { Id = 20, Name = "TP‑Link Smart TV Box", Description = "TV Box Android, biến TV thường thành Smart TV", Price = 800000m, Cost = 500000m, IsPublished = true, Stock = 150, CreatedAt = DateTime.UtcNow, CategoryId = 4, BrandId = 5 }
            );

            // --- Optional: Seed ProductImages (1 ảnh chính mỗi sản phẩm) ---
            builder.Entity<ProductImage>().HasData(
                new ProductImage { Id = 1, ProductId = 1, Url = "/images/aircon1.jpg", IsPrimary = true },
                new ProductImage { Id = 2, ProductId = 2, Url = "/images/heater1.jpg", IsPrimary = true },
                new ProductImage { Id = 3, ProductId = 3, Url = "/images/heater2.jpg", IsPrimary = true },
                new ProductImage { Id = 4, ProductId = 4, Url = "/images/aircon2.jpg", IsPrimary = true },
                new ProductImage { Id = 5, ProductId = 5, Url = "/images/airpurifier.jpg", IsPrimary = true },
                new ProductImage { Id = 6, ProductId = 6, Url = "/images/doorlock1.jpg", IsPrimary = true },
                new ProductImage { Id = 7, ProductId = 7, Url = "/images/camera1.jpg", IsPrimary = true },
                new ProductImage { Id = 8, ProductId = 8, Url = "/images/doorlock2.jpg", IsPrimary = true },
                new ProductImage { Id = 9, ProductId = 9, Url = "/images/camera2.jpg", IsPrimary = true },
                new ProductImage { Id = 10, ProductId = 10, Url = "/images/doorsensor.jpg", IsPrimary = true },
                new ProductImage { Id = 11, ProductId = 11, Url = "/images/ledbulb1.jpg", IsPrimary = true },
                new ProductImage { Id = 12, ProductId = 12, Url = "/images/switch1.jpg", IsPrimary = true },
                new ProductImage { Id = 13, ProductId = 13, Url = "/images/ledstrip1.jpg", IsPrimary = true },
                new ProductImage { Id = 14, ProductId = 14, Url = "/images/ledpanel1.jpg", IsPrimary = true },
                new ProductImage { Id = 15, ProductId = 15, Url = "/images/plug1.jpg", IsPrimary = true },
                new ProductImage { Id = 16, ProductId = 16, Url = "/images/soundbar1.jpg", IsPrimary = true },
                new ProductImage { Id = 17, ProductId = 17, Url = "/images/tv_samsung55.jpg", IsPrimary = true },
                new ProductImage { Id = 18, ProductId = 18, Url = "/images/tv_lg48.jpg", IsPrimary = true },
                new ProductImage { Id = 19, ProductId = 19, Url = "/images/speaker1.jpg", IsPrimary = true },
                new ProductImage { Id = 20, ProductId = 20, Url = "/images/tvbox1.jpg", IsPrimary = true }
            );
        }
    }
}
