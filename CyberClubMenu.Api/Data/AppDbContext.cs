using CyberClubMenu.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CyberClubMenu.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Description).IsRequired().HasMaxLength(500);
            entity.Property(p => p.Price).HasPrecision(18, 2);

            // Запрещаем каскадное удаление товаров при удалении категории:
            // категорию с товарами удалить нельзя (проверяется и в сервисном слое).
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    /// <summary>
    /// Начальное наполнение БД: ассортимент компьютерного клуба NetLounge.
    /// Игровые пакеты — реальные цены клуба, остальные позиции — типовой бар.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { Id = 1, Name = "Энергетики", Description = "Холодные энергетические напитки" },
            new ProductCategory { Id = 2, Name = "Снеки", Description = "Чипсы, сухарики, орешки и шоколадные батончики" },
            new ProductCategory { Id = 3, Name = "Горячие закуски", Description = "Горячая еда на вынос" },
            new ProductCategory { Id = 4, Name = "Игровые пакеты", Description = "Аренда игровых мест в Standard и VIP залах" });

        modelBuilder.Entity<Product>().HasData(
            // Энергетики
            new Product { Id = 1, Name = "Gorilla Energy 0.45 л", Description = "Энергетический напиток, банка 0.45 л", Price = 199m, CategoryId = 1 },
            new Product { Id = 2, Name = "Flash Up 0.45 л", Description = "Энергетический напиток, банка 0.45 л", Price = 149m, CategoryId = 1 },
            new Product { Id = 3, Name = "Tornado Energy 0.5 л", Description = "Энергетический напиток, банка 0.5 л", Price = 159m, CategoryId = 1 },
            new Product { Id = 4, Name = "Monster Energy 0.5 л", Description = "Энергетический напиток, банка 0.5 л", Price = 199m, CategoryId = 1 },
            new Product { Id = 5, Name = "Red Bull 0.25 л", Description = "Энергетический напиток, банка 0.25 л", Price = 179m, CategoryId = 1 },

            // Снеки
            new Product { Id = 6, Name = "Чипсы Lay's 90 г", Description = "Картофельные чипсы, упаковка 90 г", Price = 99m, CategoryId = 2 },
            new Product { Id = 7, Name = "Сухарики Кириешки 40 г", Description = "Пшеничные сухарики, упаковка 40 г", Price = 45m, CategoryId = 2 },
            new Product { Id = 8, Name = "Арахис солёный 50 г", Description = "Обжаренный солёный арахис, упаковка 50 г", Price = 79m, CategoryId = 2 },
            new Product { Id = 9, Name = "Snickers 50 г", Description = "Шоколадный батончик, 50 г", Price = 69m, CategoryId = 2 },
            new Product { Id = 10, Name = "Начос с сырным соусом", Description = "Кукурузные начос с тёплым сырным соусом", Price = 129m, CategoryId = 2 },

            // Горячие закуски
            new Product { Id = 11, Name = "Хот-дог", Description = "Сосиска в булочке с кетчупом и горчицей", Price = 149m, CategoryId = 3 },
            new Product { Id = 12, Name = "Пицца-ролл", Description = "Запечённый ролл с ветчиной и сыром", Price = 199m, CategoryId = 3 },
            new Product { Id = 13, Name = "Наггетсы (6 шт)", Description = "Куриные наггетсы с соусом", Price = 179m, CategoryId = 3 },
            new Product { Id = 14, Name = "Картофель фри", Description = "Картофель фри с солью", Price = 129m, CategoryId = 3 },

            // Игровые пакеты (цены клуба NetLounge)
            new Product { Id = 15, Name = "Standard зал 1 час", Description = "Игровое место в Standard зале на 1 час", Price = 110m, CategoryId = 4 },
            new Product { Id = 16, Name = "Standard зал 3 часа", Description = "Игровое место в Standard зале на 3 часа", Price = 300m, CategoryId = 4 },
            new Product { Id = 17, Name = "Standard зал 5 часов", Description = "Игровое место в Standard зале на 5 часов", Price = 500m, CategoryId = 4 },
            new Product { Id = 18, Name = "VIP зал 1 час", Description = "Игровое место в VIP зале на 1 час", Price = 220m, CategoryId = 4 },
            new Product { Id = 19, Name = "VIP ночной час 17:00–10:00", Description = "Аренда компьютера в VIP зале, действует с 17:00 до 10:00 ежедневно", Price = 275m, CategoryId = 4 }
        );
    }
}
