using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using AppDbContext = Practice3.Data.DbContext;

namespace Practice3;

public partial class SalesWindow : Window
{
    private readonly int _partnerId;
    private readonly string _resourceDirectory;

    public SalesWindow(int partnerId)
    {
        InitializeComponent();
        _partnerId = partnerId;
        _resourceDirectory = Path.Combine(AppContext.BaseDirectory, "res");
        Loaded += SalesWindow_Loaded;
    }

    private void SalesWindow_Loaded(object sender, RoutedEventArgs e)
    {
        LoadBranding();
        LoadSalesHistory();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void LoadBranding()
    {
        var logoPath = Path.Combine(_resourceDirectory, "Мастер_пол.png");
        var iconPath = Path.Combine(_resourceDirectory, "Мастер_пол.ico");

        if (File.Exists(logoPath))
        {
            LogoImage.Source = new BitmapImage(new Uri(logoPath));
        }

        if (File.Exists(iconPath))
        {
            Icon = BitmapFrame.Create(new Uri(iconPath));
        }
    }

    private void LoadSalesHistory()
    {
        try
        {
            using var db = new AppDbContext();

            var partner = db.Partners.AsNoTracking().FirstOrDefault(item => item.PartnerId == _partnerId);
            if (partner == null)
            {
                PartnerTextBlock.Text = "Партнер не найден";
                SalesDataGrid.ItemsSource = Array.Empty<SaleRow>();
                return;
            }

            PartnerTextBlock.Text = partner.CompanyName;

            var rows = db.Sales
                .AsNoTracking()
                .Where(sale => sale.PartnerId == _partnerId)
                .Include(sale => sale.Product)
                .OrderByDescending(sale => sale.SaleDate)
                .Select(sale => new SaleRow
                {
                    ProductName = sale.Product != null ? sale.Product.ProductName : string.Empty,
                    Quantity = sale.Quantity,
                    SaleDateText = sale.SaleDate.ToString("dd.MM.yyyy")
                })
                .ToList();

            SalesDataGrid.ItemsSource = rows;
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

public class SaleRow
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string SaleDateText { get; set; } = string.Empty;
}
