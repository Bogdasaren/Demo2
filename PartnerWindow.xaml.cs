using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using AppDbContext = Practice3.Data.DbContext;
using Practice3.Models;

namespace Practice3;

public partial class PartnerWindow : Window
{
    private static readonly string[] PartnerTypes = { "ООО", "ПАО", "АО", "ОАО", "ЗАО" };
    private readonly int? _partnerId;
    private readonly string _resourceDirectory;

    public PartnerWindow()
    {
        InitializeComponent();
        _resourceDirectory = Path.Combine(AppContext.BaseDirectory, "res");
        HeaderTextBlock.Text = "Добавление партнера";
        FillPartnerTypes();
        LoadBranding();
    }

    public PartnerWindow(int partnerId) : this()
    {
        _partnerId = partnerId;
        HeaderTextBlock.Text = "Редактирование партнера";
        LoadPartner();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!ValidatePartner())
            {
                return;
            }

            using var db = new AppDbContext();
            var partner = _partnerId.HasValue ? db.Partners.Find(_partnerId.Value) : new Partner();

            if (partner == null)
            {
                MessageBox.Show("Партнёр не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!_partnerId.HasValue)
            {
                db.Partners.Add(partner);
            }

            partner.CompanyName = CompanyNameTextBox.Text.Trim();
            partner.CompanyType = PartnerTypeComboBox.Text.Trim();
            partner.INN = InnTextBox.Text.Trim();
            partner.Rating = int.Parse(RatingTextBox.Text.Trim());
            partner.Address = AddressTextBox.Text.Trim();
            partner.DirectorName = DirectorNameTextBox.Text.Trim();
            partner.Phone = PhoneTextBox.Text.Trim();
            partner.Email = EmailTextBox.Text.Trim();

            db.SaveChanges();
            DialogResult = true;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void FillPartnerTypes()
    {
        PartnerTypeComboBox.Items.Clear();

        foreach (var partnerType in PartnerTypes)
        {
            PartnerTypeComboBox.Items.Add(partnerType);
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

    private void LoadPartner()
    {
        try
        {
            using var db = new AppDbContext();
            var partner = db.Partners.Find(_partnerId);

            if (partner == null)
            {
                MessageBox.Show("Партнёр не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CompanyNameTextBox.Text = partner.CompanyName;
            PartnerTypeComboBox.Text = partner.CompanyType;
            InnTextBox.Text = partner.INN;
            RatingTextBox.Text = partner.Rating.ToString();
            AddressTextBox.Text = partner.Address;
            DirectorNameTextBox.Text = partner.DirectorName;
            PhoneTextBox.Text = partner.Phone;
            EmailTextBox.Text = partner.Email;
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool ValidatePartner()
    {
        if (string.IsNullOrWhiteSpace(CompanyNameTextBox.Text) || CompanyNameTextBox.Text.Trim().Length < 2)
        {
            ShowWarning("Имя партнёра должно быть длиннее 2 символов");
            return false;
        }

        if (!PartnerTypes.Contains(PartnerTypeComboBox.Text.Trim()))
        {
            ShowWarning("Выберите тип партнера.");
            return false;
        }

        if (!int.TryParse(RatingTextBox.Text.Trim(), out var ratingValue) || ratingValue < 0)
        {
            ShowWarning("Рейтинг должен быть целым неотрицательным числом.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(InnTextBox.Text))
        {
            ShowWarning("Введите ИНН партнера.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
        {
            ShowWarning("Введите адрес партнера.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(DirectorNameTextBox.Text))
        {
            ShowWarning("Введите ФИО директора.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
        {
            ShowWarning("Введите телефон компании.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
        {
            ShowWarning("Введите email компании.");
            return false;
        }

        return true;
    }

    private static void ShowWarning(string message)
    {
        MessageBox.Show(message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
