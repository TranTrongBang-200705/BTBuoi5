using BTBuoi5.Models;
using BTBuoi5.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình quan hệ
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data cho Category
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Cuộc sống" },
                new Category { Id = 2, CategoryName = "Lập trình" },
                new Category { Id = 3, CategoryName = "Sức khỏe" }
            );

            // Seed data cho Book
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "Đắc Nhân Tâm",
                    Author = "Dale Carnegie",
                    Price = 89000,
                    Description = "Cuốn sách nổi tiếng về nghệ thuật ứng xử",
                    Image = "dac-nhan-tam.jpg",
                    CategoryId = 1
                },
                new Book
                {
                    Id = 2,
                    Title = "C# Lập Trình Cơ Bản",
                    Author = "Nguyễn Văn A",
                    Price = 120000,
                    Description = "Học lập trình C# từ cơ bản đến nâng cao",
                    Image = "csharp-basic.jpg",
                    CategoryId = 2
                },
                new Book
                {
                    Id = 3,
                    Title = "Nhà Giả Kim",
                    Author = "Paulo Coelho",
                    Price = 75000,
                    Description = "Câu chuyện về hành trình tìm kiếm giấc mơ",
                    Image = "nha-gia-kim.jpg",
                    CategoryId = 1
                }
            );
        }
    }
}