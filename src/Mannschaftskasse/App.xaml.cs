using Mannschaftskasse.Data;
using Mannschaftskasse.Services;
using Mannschaftskasse.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Mannschaftskasse;

public partial class App : Application
{
    public IServiceProvider Services { get; private set; } = null!;

    private async void App_OnStartup(object sender, StartupEventArgs e)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        var mainVm = Services.GetRequiredService<MainViewModel>();
        await mainVm.InitializeAsync().ConfigureAwait(true);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite("Data Source=mannschaftskasse.db"),
            ServiceLifetime.Transient);

        // Services
        services.AddTransient<ICsvImportService, CsvImportService>();
        services.AddTransient<IDashboardService, DashboardService>();
        services.AddTransient<IPlayerService, PlayerService>();

        // ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<PlayerListViewModel>();
        services.AddTransient<PlayerDetailViewModel>();
        services.AddTransient<ImportViewModel>();

        // Windows
        services.AddSingleton<MainWindow>();
    }
}
