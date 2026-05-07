using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Excel;
using AppDbContext = Practice3.Data.DbContext;
using Practice3.Models;

namespace Practice3.Import;

public class ExcelServices
{
    private readonly AppDbContext _db;
    private readonly string _resourceDirectory;
    private readonly CultureInfo _culture = new("ru-RU");

    public ExcelServices(AppDbContext db)
    {
        _db = db;
        _resourceDirectory = Path.Combine(AppContext.BaseDirectory, "res");
    }

    public void ImportAll()
    {
        ImportMaterialTypes();
        ImportProductTypes();
        ImportPartners();
        ImportProducts();
        ImportSales();
        _db.SaveChanges();
    }

    private void ImportMaterialTypes()
    {
        var rows = ReadRecords<MaterialTypeCsvRow, MaterialTypeCsvMap>("Material_type_import.xlsx");

        foreach (var row in rows.Where(row => !string.IsNullOrWhiteSpace(row.MaterialTypeName)))
        {
            _db.MaterialTypes.Add(new MaterialType
            {
                MaterialTypeName = row.MaterialTypeName.Trim(),
                DefectPercentage = ParsePercent(row.DefectPercentage)
            });
        }

        _db.SaveChanges();
    }

    private void ImportProductTypes()
    {
        var rows = ReadRecords<ProductTypeCsvRow, ProductTypeCsvMap>("Product_type_import.xlsx");

        foreach (var row in rows.Where(row => !string.IsNullOrWhiteSpace(row.ProductTypeName)))
        {
            _db.ProductTypes.Add(new ProductType
            {
                ProductTypeName = row.ProductTypeName.Trim(),
                ProductTypeCoefficient = ParseDecimal(row.ProductTypeCoefficient)
            });
        }

        _db.SaveChanges();
    }

    private void ImportPartners()
    {
        var rows = ReadRecords<PartnerCsvRow, PartnerCsvMap>("Partners_import.xlsx");

        foreach (var row in rows.Where(row => !string.IsNullOrWhiteSpace(row.CompanyName)))
        {
            _db.Partners.Add(new Partner
            {
                CompanyType = row.CompanyType.Trim(),
                CompanyName = row.CompanyName.Trim(),
                DirectorName = row.DirectorName.Trim(),
                Email = row.Email.Trim(),
                Phone = row.Phone.Trim(),
                Address = row.Address.Trim(),
                INN = row.INN.Trim(),
                Rating = int.Parse(row.Rating.Trim(), _culture)
            });
        }

        _db.SaveChanges();
    }

    private void ImportProducts()
    {
        var productTypes = _db.ProductTypes.ToDictionary(item => item.ProductTypeName, StringComparer.OrdinalIgnoreCase);
        var rows = ReadRecords<ProductCsvRow, ProductCsvMap>("Products_import.xlsx");

        foreach (var row in rows.Where(row => !string.IsNullOrWhiteSpace(row.ProductName)))
        {
            if (!productTypes.TryGetValue(row.ProductTypeName.Trim(), out var productType))
            {
                continue;
            }

            _db.Products.Add(new Product
            {
                ProductTypeId = productType.ProductTypeId,
                ProductName = row.ProductName.Trim(),
                ArticleNumber = row.ArticleNumber.Trim(),
                MinimumCost = ParseDecimal(row.MinimumCost)
            });
        }

        _db.SaveChanges();
    }

    private void ImportSales()
    {
        var partners = _db.Partners.ToDictionary(item => item.CompanyName, StringComparer.OrdinalIgnoreCase);
        var products = _db.Products.ToDictionary(item => item.ProductName, StringComparer.OrdinalIgnoreCase);
        var rows = ReadRecords<SaleCsvRow, SaleCsvMap>("Partner_products_import.xlsx");

        foreach (var row in rows.Where(row => !string.IsNullOrWhiteSpace(row.PartnerName) && !string.IsNullOrWhiteSpace(row.ProductName)))
        {
            if (!partners.TryGetValue(row.PartnerName.Trim(), out var partner))
            {
                continue;
            }

            if (!products.TryGetValue(row.ProductName.Trim(), out var product))
            {
                continue;
            }

            _db.Sales.Add(new Sale
            {
                PartnerId = partner.PartnerId,
                ProductId = product.ProductId,
                Quantity = int.Parse(row.Quantity.Trim(), _culture),
                SaleDate = ParseSaleDate(row.SaleDate),
                SalePrice = product.MinimumCost
            });
        }
    }

    private List<TRecord> ReadRecords<TRecord, TMap>(string fileName)
        where TMap : ClassMap<TRecord>
    {
        var path = Path.Combine(_resourceDirectory, fileName);
        var configuration = new CsvConfiguration(_culture)
        {
            BadDataFound = null,
            MissingFieldFound = null,
            HeaderValidated = null,
            PrepareHeaderForMatch = args => args.Header.Trim().Trim('\uFEFF')
        };

        using var parser = new ExcelParser(path, string.Empty, configuration);
        using var csv = new CsvReader(parser);
        csv.Context.RegisterClassMap<TMap>();
        return csv.GetRecords<TRecord>().ToList();
    }

    private decimal ParseDecimal(string value)
    {
        return decimal.Parse(value.Trim(), NumberStyles.Number, _culture);
    }

    private decimal ParsePercent(string value)
    {
        return decimal.Parse(value.Replace("%", string.Empty).Trim(), NumberStyles.Number, _culture);
    }

    private DateTime ParseSaleDate(string value)
    {
        var normalizedValue = value.Trim();
        var formats = new[] { "dd.MM.yyyy", "dd.MM.yyyy H:mm:ss", "dd.MM.yyyy HH:mm:ss", "dd.MM.yyyy H:mm", "dd.MM.yyyy HH:mm" };

        foreach (var format in formats)
        {
            if (DateTime.TryParseExact(normalizedValue, format, _culture, DateTimeStyles.None, out var parsedDate))
            {
                return parsedDate;
            }
        }

        if (DateTime.TryParse(normalizedValue, _culture, DateTimeStyles.None, out var cultureParsedDate))
        {
            return cultureParsedDate;
        }

        if (DateTime.TryParse(normalizedValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var invariantParsedDate))
        {
            return invariantParsedDate;
        }

        throw new FormatException("Не удалось распознать дату продажи: " + value);
    }

    private sealed class MaterialTypeCsvRow
    {
        public string MaterialTypeName { get; set; } = string.Empty;
        public string DefectPercentage { get; set; } = string.Empty;
    }

    private sealed class ProductTypeCsvRow
    {
        public string ProductTypeName { get; set; } = string.Empty;
        public string ProductTypeCoefficient { get; set; } = string.Empty;
    }

    private sealed class PartnerCsvRow
    {
        public string CompanyType { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string DirectorName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string INN { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
    }

    private sealed class ProductCsvRow
    {
        public string ProductTypeName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ArticleNumber { get; set; } = string.Empty;
        public string MinimumCost { get; set; } = string.Empty;
    }

    private sealed class SaleCsvRow
    {
        public string PartnerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string SaleDate { get; set; } = string.Empty;
    }

    private sealed class MaterialTypeCsvMap : ClassMap<MaterialTypeCsvRow>
    {
        public MaterialTypeCsvMap()
        {
            Map(row => row.MaterialTypeName).Name("Тип материала");
            Map(row => row.DefectPercentage).Name("Процент брака материала");
        }
    }

    private sealed class ProductTypeCsvMap : ClassMap<ProductTypeCsvRow>
    {
        public ProductTypeCsvMap()
        {
            Map(row => row.ProductTypeName).Name("Тип продукции");
            Map(row => row.ProductTypeCoefficient).Name("Коэффициент типа продукции");
        }
    }

    private sealed class PartnerCsvMap : ClassMap<PartnerCsvRow>
    {
        public PartnerCsvMap()
        {
            Map(row => row.CompanyType).Name("Тип партнера");
            Map(row => row.CompanyName).Name("Наименование партнера");
            Map(row => row.DirectorName).Name("Директор");
            Map(row => row.Email).Name("Электронная почта партнера");
            Map(row => row.Phone).Name("Телефон партнера");
            Map(row => row.Address).Name("Юридический адрес партнера");
            Map(row => row.INN).Name("ИНН");
            Map(row => row.Rating).Name("Рейтинг");
        }
    }

    private sealed class ProductCsvMap : ClassMap<ProductCsvRow>
    {
        public ProductCsvMap()
        {
            Map(row => row.ProductTypeName).Name("Тип продукции");
            Map(row => row.ProductName).Name("Наименование продукции");
            Map(row => row.ArticleNumber).Name("Артикул");
            Map(row => row.MinimumCost).Name("Минимальная стоимость для партнера");
        }
    }

    private sealed class SaleCsvMap : ClassMap<SaleCsvRow>
    {
        public SaleCsvMap()
        {
            Map(row => row.PartnerName).Name("Наименование партнера");
            Map(row => row.ProductName).Name("Продукция");
            Map(row => row.Quantity).Name("Количество продукции");
            Map(row => row.SaleDate).Name("Дата продажи");
        }
    }
}
