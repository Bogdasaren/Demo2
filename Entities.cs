using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practice3.Models;

[Index(nameof(MaterialTypeName), IsUnique = true)]
public class MaterialType
{
    [Key]
    public int MaterialTypeId { get; set; }

    public string MaterialTypeName { get; set; } = string.Empty;

    public decimal DefectPercentage { get; set; }
}

[Index(nameof(INN), IsUnique = true)]
public class Partner
{
    [Key]
    public int PartnerId { get; set; }

    public string CompanyType { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    public string DirectorName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string INN { get; set; } = string.Empty;

    public int Rating { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

[Index(nameof(ProductTypeName), IsUnique = true)]
public class ProductType
{
    [Key]
    public int ProductTypeId { get; set; }

    public string ProductTypeName { get; set; } = string.Empty;

    public decimal ProductTypeCoefficient { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

[Index(nameof(ArticleNumber), IsUnique = true)]
public class Product
{
    [Key]
    public int ProductId { get; set; }

    public int ProductTypeId { get; set; }

    [ForeignKey(nameof(ProductTypeId))]
    public ProductType? ProductType { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ArticleNumber { get; set; } = string.Empty;

    public decimal MinimumCost { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

public class Sale
{
    [Key]
    public int SaleId { get; set; }

    public int PartnerId { get; set; }

    [ForeignKey(nameof(PartnerId))]
    public Partner? Partner { get; set; }

    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public DateTime SaleDate { get; set; }

    public decimal SalePrice { get; set; }
}
