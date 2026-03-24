using Microsoft.EntityFrameworkCore;

namespace WebsiteBanHang.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Dòng này báo cho code biết: Hãy tạo một bảng tên là Products trong Database
        // dựa trên cấu trúc của class Product mà bạn đã tạo ở Bài 2
        public DbSet<Product> Products { get; set; }
    }
}