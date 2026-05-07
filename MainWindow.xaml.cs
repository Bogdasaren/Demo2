using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using AppDbContext = Practice3.Data.DbContext;
using Practice3.Models;

namespace Practice3;

public partial class MainWindow : Window
{
    private readonly string _resourceDirectory;

    public MainWindow()
    {
        InitializeComponent();
        _resourceDirectory = Path.Combine(AppContext.BaseDirectory, "res");
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        LoadBranding();
        LoadPartners();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        OpenPartnerWindow(null);
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedPartner = GetSelectedPartner();

        if (selectedPartner == null)
        {
            MessageBox.Show("Выберите партнера", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        OpenPartnerWindow(selectedPartner.PartnerId);
    }

    private void HistoryButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedPartner = GetSelectedPartner();

        if (selectedPartner == null)
        {
            MessageBox.Show("Выберите партнера", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            var salesWindow = new SalesWindow(selectedPartner.PartnerId);
            salesWindow.Owner = this;
            salesWindow.ShowDialog();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void PartnersListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        var selectedPartner = GetSelectedPartner();

        if (selectedPartner != null)
        {
            OpenPartnerWindow(selectedPartner.PartnerId);
        }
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

    private void LoadPartners()
    {
        try
        {
            if (!File.Exists(AppDbContext.DatabasePath))
            {
                PartnersListBox.ItemsSource = Array.Empty<PartnerRow>();
                return;
            }

            using var db = new AppDbContext();

            var partners = db.Partners
                .AsNoTracking()
                .GroupJoin(
                    db.Sales.AsNoTracking(),
                    partner => partner.PartnerId,
                    sale => sale.PartnerId,
                    (partner, sales) => new { Partner = partner, TotalQuantity = sales.Sum(sale => (int?)sale.Quantity) ?? 0 })
                .OrderBy(item => item.Partner.CompanyName)
                .ToList();

            PartnersListBox.ItemsSource = partners
                .Select(item => BuildPartnerRow(item.Partner, PartnerDiscounts.CalculateDiscount(item.TotalQuantity)))
                .ToList();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            PartnersListBox.ItemsSource = Array.Empty<PartnerRow>();
        }
    }

    private void OpenPartnerWindow(int? partnerId)
    {
        try
        {
            var partnerWindow = partnerId.HasValue ? new PartnerWindow(partnerId.Value) : new PartnerWindow();
            partnerWindow.Owner = this;

            if (partnerWindow.ShowDialog() == true)
            {
                LoadPartners();
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private PartnerRow? GetSelectedPartner()
    {
        return PartnersListBox.SelectedItem as PartnerRow;
    }

    private static PartnerRow BuildPartnerRow(Partner partner, int discount)
    {
        return new PartnerRow
        {
            PartnerId = partner.PartnerId,
            CompanyNameValue = partner.CompanyName,
            DirectorNameValue = partner.DirectorName,
            PhoneValue = partner.Phone,
            EmailValue = partner.Email,
            InnValue = partner.INN,
            RatingValue = partner.Rating,
            DiscountValue = discount,
            HeaderText = partner.CompanyType + " | " + partner.CompanyName,
            DirectorText = partner.DirectorName,
            PhoneText = partner.Phone,
            RatingText = "Рейтинг: " + partner.Rating,
            DiscountText = discount + "%"
        };
    }
}

public class PartnerRow
{
    public int PartnerId { get; set; }
    public string CompanyNameValue { get; set; } = string.Empty;
    public string DirectorNameValue { get; set; } = string.Empty;
    public string PhoneValue { get; set; } = string.Empty;
    public string EmailValue { get; set; } = string.Empty;
    public string InnValue { get; set; } = string.Empty;
    public int RatingValue { get; set; }
    public int DiscountValue { get; set; }
    public string HeaderText { get; set; } = string.Empty;
    public string DirectorText { get; set; } = string.Empty;
    public string PhoneText { get; set; } = string.Empty;
    public string RatingText { get; set; } = string.Empty;
    public string DiscountText { get; set; } = string.Empty;
}
