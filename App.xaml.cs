using System.Windows;
using Practice3.Import;
using AppDbContext = Practice3.Data.DbContext;

namespace Practice3;

public class App : Application
{
    [STAThread]
    public static void Main()
    {
        var application = new App();
        application.Run();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        InitializeData();

        var startWindow = new MainWindow();
        MainWindow = startWindow;
        startWindow.Show();
    }

    private static void InitializeData()
    {
        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (db.Partners.Any())
            {
                return;
            }

            var loader = new ExcelServices(db);
            loader.ImportAll();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "Ошибка запуска",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
