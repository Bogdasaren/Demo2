using System.IO;
using Microsoft.EntityFrameworkCore;
using Practice3.Models;

namespace Practice3.Data;

public class DbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public static string DatabasePath => Path.Combine(AppContext.BaseDirectory, "partner-system.db");

    public DbSet<MaterialType> MaterialTypes => Set<MaterialType>();

    public DbSet<Partner> Partners => Set<Partner>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductType> ProductTypes => Set<ProductType>();

    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaterialType>()
            .ToTable(table => table.HasCheckConstraint("CK_MaterialType_DefectPercentage", "DefectPercentage >= 0 AND DefectPercentage <= 100"));

        modelBuilder.Entity<Partner>()
            .ToTable(table =>
            {
                table.HasCheckConstraint("CK_Partner_Rating", "Rating >= 0");
                table.HasCheckConstraint("CK_Partner_Email", "instr(Email, '@') > 1");
            });

        modelBuilder.Entity<ProductType>()
            .ToTable(table => table.HasCheckConstraint("CK_ProductType_Coefficient", "ProductTypeCoefficient > 0"));

        modelBuilder.Entity<Product>()
            .ToTable(table => table.HasCheckConstraint("CK_Product_MinimumCost", "MinimumCost >= 0"));

        modelBuilder.Entity<Sale>()
            .ToTable(table =>
            {
                table.HasCheckConstraint("CK_Sale_Quantity", "Quantity > 0");
                table.HasCheckConstraint("CK_Sale_Price", "SalePrice >= 0");
            });

        modelBuilder.Entity<Product>()
            .HasOne(product => product.ProductType)
            .WithMany(productType => productType.Products)
            .HasForeignKey(product => product.ProductTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasOne(sale => sale.Partner)
            .WithMany(partner => partner.Sales)
            .HasForeignKey(sale => sale.PartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasOne(sale => sale.Product)
            .WithMany(product => product.Sales)
            .HasForeignKey(sale => sale.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
